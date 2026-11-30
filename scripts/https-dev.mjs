// Throwaway dev-only HTTPS front for `next dev`.
//
// Why this exists: Next.js 16 (Turbopack) does not reliably honor the
// HTTPS=true / SSL_CERT_FILE env vars, but camera/geolocation/orientation
// APIs only work in a secure context (HTTPS or localhost). For on-device QA
// we need a real HTTPS listener on the LAN IP. This script starts `next dev`
// on an internal HTTP port, then fronts it with a TLS listener using a
// self-signed cert (see .cert/, gitignored).
//
// Dev-only. Never imported by the app. Not part of the production build.

import { spawn } from "node:child_process";
import { createRequire } from "node:module";
import http from "node:http";
import https from "node:https";
import { readFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";
import { dirname, join } from "node:path";

const require = createRequire(import.meta.url);
const __dirname = dirname(fileURLToPath(import.meta.url));
const repoRoot = join(__dirname, "..");

const HTTPS_PORT = Number(process.env.HTTPS_PORT ?? 3000);
const INTERNAL_PORT = Number(process.env.INTERNAL_PORT ?? 3999);
const HOST = "0.0.0.0";
const CERT_FILE = process.env.SSL_CERT_FILE ?? join(repoRoot, ".cert", "cert.pem");
const KEY_FILE = process.env.SSL_KEY_FILE ?? join(repoRoot, ".cert", "key.pem");

const [cert, key] = await Promise.all([
  readFile(CERT_FILE),
  readFile(KEY_FILE),
]);

// Forward a single incoming request to the internal HTTP dev server.
function proxy(req, res) {
  const target = new URL(req.url, `http://127.0.0.1:${INTERNAL_PORT}`);
  const proxyReq = http.request(
    target,
    {
      method: req.method,
      headers: { ...req.headers, host: target.host },
    },
    (proxyRes) => {
      // RFC 6455: never let a proxy upgrade a websocket response through here;
      // HMR websockets are handled by the upgrade listener below.
      res.writeHead(proxyRes.statusCode ?? 502, proxyRes.headers);
      proxyRes.pipe(res);
    },
  );
  proxyReq.on("error", (error) => {
    if (!res.headersSent) res.writeHead(502);
    res.end(`Dev proxy error: ${error.message}`);
  });
  req.pipe(proxyReq);
}

const httpsServer = https.createServer({ cert, key }, proxy);

// Websocket / HMR upgrade forwarding (so Fast Refresh keeps working on phone).
httpsServer.on("upgrade", (req, socket) => {
  const target = new URL(req.url, `http://127.0.0.1:${INTERNAL_PORT}`);
  const proxyReq = http.request(
    target,
    {
      method: req.method,
      headers: { ...req.headers, host: target.host },
      // Hint to the dev server that the client is on HTTPS, so it advertises
      // the correct wss:// HMR URL rather than ws:// (mixed content).
      "x-forwarded-proto": "https",
    },
  );
  proxyReq.on("upgrade", (proxyRes) => {
    socket.write(
      `HTTP/1.1 101 Switching Protocols\r\n` +
        Object.entries(proxyRes.headers)
          .map(([k, v]) => `${k}: ${v}`)
          .join("\r\n") +
        "\r\n\r\n",
    );
    proxyRes.pipe(socket);
    socket.pipe(proxyRes);
  });
  proxyReq.on("error", () => socket.destroy());
  proxyReq.end();
});

httpsServer.listen(HTTPS_PORT, HOST, () => {
  console.log(`\n  ▲ HTTPS dev front ready:`);
  console.log(`    - Phone:  https://192.168.2.11:${HTTPS_PORT}   (tap through the warning)`);
  console.log(`    - Local:  https://localhost:${HTTPS_PORT}`);
  console.log(`    (proxying to internal HTTP next dev on :${INTERNAL_PORT})\n`);
});

// Start the real Next dev server on the internal port.
const nextBin = require.resolve("next/dist/bin/next");
const nextDev = spawn(
  process.execPath,
  [nextBin, "dev", "--hostname", "127.0.0.1", "--port", String(INTERNAL_PORT)],
  { cwd: repoRoot, stdio: "inherit", env: { ...process.env, PORT: String(INTERNAL_PORT) } },
);

nextDev.on("exit", (code) => {
  httpsServer.close();
  process.exit(code ?? 0);
});

process.on("SIGINT", () => nextDev.kill("SIGINT"));
process.on("SIGTERM", () => nextDev.kill("SIGTERM"));
