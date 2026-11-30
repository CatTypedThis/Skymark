package org.skymark.proof;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import com.unity3d.player.UnityPlayer;
import com.unity3d.player.UnityPlayerActivity;
import java.io.OutputStream;
import java.nio.charset.StandardCharsets;

/** A document save is invoked only by the tester's explicit export action. */
public class ProofActivity extends UnityPlayerActivity {
    private static final int SAVE_PROOF = 5021;
    private String pendingBundle;

    public void saveProof(String bundle) {
        runOnUiThread(() -> {
            if (pendingBundle != null) { result("export-busy"); return; }
            pendingBundle = bundle;
            Intent intent = new Intent(Intent.ACTION_CREATE_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE);
            intent.setType("application/json");
            intent.putExtra(Intent.EXTRA_TITLE, "skymark-redacted-proof.json");
            try { startActivityForResult(intent, SAVE_PROOF); }
            catch (Exception ex) { pendingBundle = null; result("export-picker-unavailable"); }
        });
    }

    @Override protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        if (requestCode != SAVE_PROOF) return;
        String bundle = pendingBundle;
        pendingBundle = null;
        if (resultCode != Activity.RESULT_OK) { result("export-cancelled"); return; }
        if (bundle == null || data == null || data.getData() == null) { result("export-failed"); return; }
        try (OutputStream stream = getContentResolver().openOutputStream(data.getData(), "wt")) {
            if (stream == null) throw new java.io.IOException("No output stream");
            stream.write(bundle.getBytes(StandardCharsets.UTF_8));
            stream.flush();
            result("export-saved");
        } catch (Exception ex) { result("export-write-failed"); }
    }

    private void result(String status) {
        UnityPlayer.UnitySendMessage("Proof instrument", "OnExportResult", status);
    }
}
