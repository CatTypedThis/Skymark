"use client";

// PROTOTYPE — throwaway. Three camera-instrument variants, switchable via
// `?variant=`, on the existing `/` route.

import {
  ArrowLeft,
  ArrowRight,
  Check,
  ChevronRight,
  CircleDot,
  Compass,
  Crosshair,
  EyeOff,
  LocateFixed,
  LockKeyhole,
  Menu,
  RotateCcw,
  Sparkles,
  Target,
  X,
} from "lucide-react";
import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import styles from "./camera-journey-prototype.module.css";

type VariantKey = "A" | "B" | "C";

type JourneyState = {
  key: string;
  phase: "place" | "recover" | "approach" | "arrive";
  short: string;
  instruction: string;
  detail: string;
  distance: string;
  precision: string;
  beacon: "none" | "preview" | "visible" | "partial" | "skyward" | "near";
  action: string;
};

const JOURNEY: JourneyState[] = [
  {
    key: "target",
    phase: "place",
    short: "Target",
    instruction: "Choose the real spot",
    detail: "Tap anywhere to move the quiet reticle, or align the center and hold steady.",
    distance: "148 m",
    precision: "Resolving depth",
    beacon: "none",
    action: "Tap to choose",
  },
  {
    key: "lock",
    phase: "place",
    short: "Lock",
    instruction: "Spot selected",
    detail: "The base preview identifies your tapped spot. Tap elsewhere to adjust before placing it.",
    distance: "147.6 m",
    precision: "± 1.8 m",
    beacon: "preview",
    action: "Place Beacon",
  },
  {
    key: "saved",
    phase: "place",
    short: "Saved",
    instruction: "Beacon anchored",
    detail: "One identity now persists across this camera journey and the later return.",
    distance: "148 m",
    precision: "Anchor saved",
    beacon: "visible",
    action: "Start return",
  },
  {
    key: "recover",
    phase: "recover",
    short: "Recover",
    instruction: "Finding the saved anchor",
    detail: "A coarse cue guides motion, but Skymark does not draw a precise Beacon yet.",
    distance: "126 m",
    precision: "Coarse · ± 16 m",
    beacon: "none",
    action: "Walk right",
  },
  {
    key: "occluded",
    phase: "recover",
    short: "Occluded",
    instruction: "Same Beacon, partly hidden",
    detail: "The building masks the lower column while the skyward signal stays visible.",
    distance: "82 m",
    precision: "World aligned",
    beacon: "partial",
    action: "Continue around",
  },
  {
    key: "hidden",
    phase: "recover",
    short: "Hidden",
    instruction: "Beacon base is hidden",
    detail: "The building hides the selected spot and lower column; the skyward signal still clears it.",
    distance: "61 m",
    precision: "Anchor preserved",
    beacon: "skyward",
    action: "Move left",
  },
  {
    key: "reacquire",
    phase: "recover",
    short: "Reacquire",
    instruction: "Beacon reacquired",
    detail: "The same anchor emerges from the obstacle and settles before precise guidance resumes.",
    distance: "34 m",
    precision: "Stable · ± 2.2 m",
    beacon: "visible",
    action: "Approach",
  },
  {
    key: "approach",
    phase: "approach",
    short: "Approach",
    instruction: "Find the Beacon base",
    detail: "Near-field presentation shifts attention from the skyward column to the intended spot.",
    distance: "7 m",
    precision: "Stable · ± 1.4 m",
    beacon: "near",
    action: "Inspect the spot",
  },
  {
    key: "arrival",
    phase: "arrive",
    short: "Arrive",
    instruction: "Is this the spot?",
    detail: "Arrival is an explicit recognition decision, never a silent GPS-radius event.",
    distance: "2.1 m",
    precision: "Stable for 5 s",
    beacon: "near",
    action: "Confirm arrival",
  },
];

const VARIANTS: Array<{ key: VariantKey; name: string }> = [
  { key: "A", name: "Optical lock" },
  { key: "B", name: "Journey rail" },
  { key: "C", name: "Signal thread" },
];

export function CameraJourneyPrototype({ initialVariant }: { initialVariant: VariantKey }) {
  const router = useRouter();
  const [variant, setVariant] = useState<VariantKey>(initialVariant);
  const [step, setStep] = useState(0);
  const [arrivalConfirmed, setArrivalConfirmed] = useState(false);
  const state = JOURNEY[step];

  const setVariantInUrl = useCallback(
    (next: VariantKey) => {
      setVariant(next);
      router.replace(`/?variant=${next}`, { scroll: false });
    },
    [router],
  );

  const cycleVariant = useCallback(
    (direction: -1 | 1) => {
      const index = VARIANTS.findIndex((item) => item.key === variant);
      const nextIndex = (index + direction + VARIANTS.length) % VARIANTS.length;
      setVariantInUrl(VARIANTS[nextIndex].key);
    },
    [setVariantInUrl, variant],
  );

  useEffect(() => {
    function onKeyDown(event: KeyboardEvent) {
      const target = event.target as HTMLElement | null;
      if (target?.matches("input, textarea, [contenteditable='true']")) return;
      if (event.key === "ArrowLeft") cycleVariant(-1);
      if (event.key === "ArrowRight") cycleVariant(1);
    }
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [cycleVariant]);

  function moveStep(direction: -1 | 1) {
    if (direction === 1 && step === JOURNEY.length - 1) {
      setArrivalConfirmed(true);
      return;
    }
    setArrivalConfirmed(false);
    setStep((current) => Math.min(JOURNEY.length - 1, Math.max(0, current + direction)));
  }

  function selectStep(next: number) {
    setArrivalConfirmed(false);
    setStep(next);
  }

  const shared = { state, step, selectStep, moveStep, arrivalConfirmed };

  return (
    <main className={styles.prototype} data-variant={variant}>
      <div className={styles.prototypeStage}>
        <aside className={styles.reviewPanel} aria-label="Prototype review focus">
          <span className={styles.reviewEyebrow}>This round · Variant {variant}</span>
          <h1>{variant === "C" ? "Peripheral instrument" : "Camera journey"}</h1>
          {variant === "C" ? (
            <>
              <p>Judge whether camera telemetry can explain placement and navigation while leaving the world itself dominant.</p>
              <ol>
                <li>Try aligning the center reticle, then tap elsewhere to place off-center.</li>
                <li>Check whether the edge readouts are useful without demanding attention.</li>
                <li>Advance the journey and judge whether the Beacon remains the clear focus.</li>
              </ol>
            </>
          ) : (
            <p>Move through all nine states and judge how much interface should remain over the camera.</p>
          )}
          <StateStrip step={step} setStep={selectStep} />
        </aside>

        <div className={styles.phoneFrame} aria-label="Android phone preview">
          <span className={styles.phoneCamera} aria-hidden="true" />
          <div className={styles.phoneScreen}>
            {variant === "A" ? <VariantA {...shared} /> : null}
            {variant === "B" ? <VariantB {...shared} /> : null}
            {variant === "C" ? <VariantC {...shared} /> : null}
          </div>
        </div>
      </div>
      <PrototypeSwitcher variant={variant} onCycle={cycleVariant} />
    </main>
  );
}

type VariantProps = {
  state: JourneyState;
  step: number;
  selectStep: (step: number) => void;
  moveStep: (direction: -1 | 1) => void;
  arrivalConfirmed: boolean;
};

function CameraWorld({ state, children, className = "", beaconPosition, onWorldTap }: {
  state: JourneyState;
  children?: React.ReactNode;
  className?: string;
  beaconPosition?: { x: number; y: number } | null;
  onWorldTap?: (event: React.PointerEvent<HTMLDivElement>) => void;
}) {
  const beaconStyle = beaconPosition
    ? ({ "--beacon-x": `${beaconPosition.x}%`, "--beacon-y": `${100 - beaconPosition.y}%` } as React.CSSProperties)
    : undefined;
  return (
    <div className={`${styles.cameraWorld} ${styles[`scene_${state.key}`]} ${className}`} onPointerUp={onWorldTap}>
      <div className={styles.exposure} />
      <div className={styles.scanTexture} />
      {state.beacon !== "none" ? (
        <div className={`${styles.beacon} ${styles[`beacon_${state.beacon}`]}`} style={beaconStyle} aria-label="Beacon">
          <span className={styles.beaconGlow} />
          <span className={styles.beaconShaft} />
          <span className={styles.beaconBase} />
        </div>
      ) : null}
      {(state.key === "occluded" || state.key === "hidden") ? <div className={styles.occluder} aria-hidden="true" /> : null}
      {children}
    </div>
  );
}

function StateStrip({ step, setStep }: { step: number; setStep: (step: number) => void }) {
  return (
    <nav className={styles.stateStrip} aria-label="Journey states">
      {JOURNEY.map((item, index) => (
        <button
          type="button"
          key={item.key}
          className={index === step ? styles.activeState : ""}
          onClick={() => setStep(index)}
          title={item.instruction}
        >
          <span>{index + 1}</span>
          {item.short}
        </button>
      ))}
    </nav>
  );
}

function VariantA({ state, step, moveStep, arrivalConfirmed }: VariantProps) {
  const authoring = state.key === "target" || state.key === "lock";
  const isLocked = state.key === "lock";
  return (
    <section className={styles.variantA} aria-label="Variant A — Optical lock">
      <CameraWorld state={state}>
        <header className={styles.aHeader}>
          <div className={styles.wordmark}><Sparkles size={16} /> Skymark</div>
          <div className={styles.aPhase}>{phaseLabel(state.phase)} · {step + 1}/9</div>
        </header>

        {state.key === "recover" ? (
          <div className={styles.coarseArrow}><ChevronRight size={34} /><span>Coarse direction</span></div>
        ) : null}
        {state.key === "hidden" ? (
          <div className={styles.blockedCue}><EyeOff size={18} /><span>Base behind building</span><ArrowLeft size={18} /></div>
        ) : null}

        {authoring ? (
          <>
            <div className={`${styles.opticalReticle} ${isLocked ? styles.opticalReticleLocked : ""}`}>
              <span /><span /><span /><span />
              {isLocked ? <LockKeyhole size={20} /> : <Crosshair size={18} />}
            </div>
            <div className={styles.aReadout}>
              <span>{state.distance}</span>
              <strong>{state.instruction}</strong>
              <small>{state.precision}</small>
            </div>
          </>
        ) : null}

        <div className={`${styles.aDock} ${!authoring ? styles.aDockCompact : ""}`}>
          <div className={styles.aSummary}>
            <strong>{state.instruction}</strong>
            <span>{state.distance} · {state.precision}</span>
          </div>
          {authoring ? <p>{state.detail}</p> : null}
          <div className={styles.aControls}>
            <button type="button" onClick={() => moveStep(-1)} disabled={step === 0}><ArrowLeft size={18} /></button>
            <button type="button" className={styles.aPrimary} onClick={() => moveStep(1)} disabled={arrivalConfirmed}>
              {arrivalConfirmed ? "Arrival confirmed" : state.action}{arrivalConfirmed ? <Check size={18} /> : <ChevronRight size={18} />}
            </button>
          </div>
        </div>
      </CameraWorld>
    </section>
  );
}

function VariantB({ state, step, moveStep, arrivalConfirmed }: VariantProps) {
  const phaseIndex = ["place", "recover", "approach", "arrive"].indexOf(state.phase);
  const [railOpen, setRailOpen] = useState(false);
  return (
    <section className={styles.variantB} aria-label="Variant B — Journey rail">
      <CameraWorld state={state} className={styles.bWorld}>
        <button type="button" className={styles.railToggle} onClick={() => setRailOpen(true)} aria-label="Open journey rail">
          <Menu size={20} /><span>{phaseLabel(state.phase)}</span>
        </button>
        {railOpen ? <button type="button" className={styles.railScrim} onClick={() => setRailOpen(false)} aria-label="Close journey rail" /> : null}
        <aside className={`${styles.journeyRail} ${railOpen ? styles.journeyRailOpen : ""}`}>
          <div className={styles.bBrand}>
            <CircleDot size={18} /><span>Skymark journey</span>
            <button type="button" onClick={() => setRailOpen(false)} aria-label="Close journey rail"><X size={18} /></button>
          </div>
          {[
            ["place", "Target"],
            ["recover", "Navigate"],
            ["approach", "Approach"],
            ["arrive", "Arrive"],
          ].map(([key, label], index) => (
            <div key={key} className={`${styles.railItem} ${index <= phaseIndex ? styles.railDone : ""} ${state.phase === key ? styles.railCurrent : ""}`}>
              <span>{index < phaseIndex ? <Check size={13} /> : index + 1}</span>
              <strong>{label}</strong>
            </div>
          ))}
          <div className={styles.railMeasure}><span>{state.distance}</span><small>{state.precision}</small></div>
        </aside>

        {state.key === "target" || state.key === "lock" ? <div className={styles.bTarget}><Target size={28} /></div> : null}
        {state.key === "recover" || state.key === "hidden" ? (
          <div className={styles.bGuidance}><Compass size={21} /><strong>{state.action}</strong><span>Beacon remains saved</span></div>
        ) : null}

        <article className={styles.bCard}>
          <span className={styles.eyebrow}>{state.short} · step {step + 1}</span>
          <h1>{state.instruction}</h1>
          <p>{state.detail}</p>
          <div className={styles.bCardActions}>
            <button type="button" onClick={() => moveStep(-1)} disabled={step === 0}>Back</button>
            <button type="button" onClick={() => moveStep(1)} disabled={arrivalConfirmed}>{arrivalConfirmed ? "Arrival confirmed" : state.action}{arrivalConfirmed ? <Check size={17} /> : <ChevronRight size={17} />}</button>
          </div>
        </article>
      </CameraWorld>
    </section>
  );
}

function VariantC({ state, step, selectStep, moveStep, arrivalConfirmed }: VariantProps) {
  const remainingMeters = Number.parseFloat(state.distance);
  const progress = Math.round(Math.max(0, Math.min(100, (1 - remainingMeters / 148) * 100)));
  const [targetPoint, setTargetPoint] = useState<{ x: number; y: number } | null>(null);
  const placementPoint = targetPoint ?? { x: 50, y: 48 };
  const canPlace = state.key === "target" || state.key === "lock";

  function handleWorldTap(event: React.PointerEvent<HTMLDivElement>) {
    if (!canPlace) return;
    const target = event.target as HTMLElement;
    if (target.closest("button, nav, header, [data-no-place]")) return;
    const bounds = event.currentTarget.getBoundingClientRect();
    setTargetPoint({
      x: Math.max(8, Math.min(92, ((event.clientX - bounds.left) / bounds.width) * 100)),
      y: Math.max(12, Math.min(82, ((event.clientY - bounds.top) / bounds.height) * 100)),
    });
    if (state.key === "target") selectStep(1);
  }

  function restartJourney() {
    setTargetPoint(null);
    selectStep(0);
  }

  return (
    <section className={styles.variantC} aria-label="Variant C — Signal thread">
      <CameraWorld
        state={state}
        className={`${styles.cWorld} ${canPlace ? styles.cWorldPlacing : ""}`}
        beaconPosition={step <= 2 ? targetPoint : null}
        onWorldTap={handleWorldTap}
      >
        <div className={styles.cScanState} data-no-place>
          <span>{state.key === "target" ? "SCAN · TAP SCREEN" : state.key === "lock" ? "SPOT ACQUIRED" : phaseLabel(state.phase).toUpperCase()}</span>
          <i><b style={{ width: `${Math.max(18, (step + 1) / JOURNEY.length * 100)}%` }} /></i>
        </div>

        <div className={styles.cTelemetry} data-no-place>
          <div><small>GPS ACC</small><strong>{state.precision.replace("Stable · ", "")}</strong></div>
          <div><small>HDG</small><strong>254°</strong><i /></div>
          <div><small><b /> LIVE</small><strong>-7.2°</strong><em>PITCH</em></div>
        </div>

        {!canPlace ? (
          <div className={styles.signalThread} style={{ "--progress": `${progress}%` } as React.CSSProperties}>
            <span className={styles.threadOrigin}><LocateFixed size={12} /></span>
            <span className={styles.threadPulse} />
            <span className={styles.threadDistance}>{state.distance}</span>
            <span className={styles.threadDestination}><Sparkles size={12} /></span>
          </div>
        ) : null}

        {canPlace ? (
          <div
            className={`${styles.cPlacementReticle} ${targetPoint ? styles.cPlacementReticleSelected : ""}`}
            style={{ "--target-x": `${placementPoint.x}%`, "--target-y": `${placementPoint.y}%` } as React.CSSProperties}
            aria-label={targetPoint ? "Selected Beacon base" : "Center aiming reticle"}
          >
            <span /><span /><span /><span />
            <i />
          </div>
        ) : null}

        {targetPoint && canPlace ? (
          <div
            className={styles.cAnchorTag}
            style={{ "--target-x": `${targetPoint.x}%`, "--target-y": `${targetPoint.y}%` } as React.CSSProperties}
            data-no-place
          >
            <span>BEACON</span><strong>{state.distance}</strong>
          </div>
        ) : null}

        <button type="button" className={`${styles.cCornerControl} ${styles.cRestart}`} onClick={restartJourney} aria-label="Restart journey">
          <RotateCcw size={15} /><small>RESET</small>
        </button>

        <div className={styles.cStateReadout} data-no-place>
          <span>{state.key === "target" ? "TAP A SPOT OR ALIGN CENTER" : state.instruction.toUpperCase()}</span>
          <small>{state.distance} · {step + 1}/{JOURNEY.length}</small>
        </div>

        {state.key !== "target" ? (
          <button type="button" className={`${styles.cCornerControl} ${styles.cAdvance}`} onClick={() => moveStep(1)} disabled={arrivalConfirmed} aria-label={arrivalConfirmed ? "Arrival confirmed" : state.action}>
            {arrivalConfirmed ? <Check size={15} /> : <ChevronRight size={15} />}
            <small>{arrivalConfirmed ? "DONE" : state.key === "lock" ? "PLACE" : "NEXT"}</small>
          </button>
        ) : null}
      </CameraWorld>
    </section>
  );
}

function PrototypeSwitcher({ variant, onCycle }: { variant: VariantKey; onCycle: (direction: -1 | 1) => void }) {
  const current = VARIANTS.find((item) => item.key === variant)!;
  return (
    <div className={styles.switcher} aria-label="Prototype variant switcher">
      <button type="button" onClick={() => onCycle(-1)} aria-label="Previous variant"><ArrowLeft size={17} /></button>
      <span><small>PROTOTYPE</small><strong>{current.key} — {current.name}</strong></span>
      <button type="button" onClick={() => onCycle(1)} aria-label="Next variant"><ArrowRight size={17} /></button>
    </div>
  );
}

function phaseLabel(phase: JourneyState["phase"]) {
  return phase === "place" ? "Placement" : phase === "recover" ? "Recovery" : phase === "approach" ? "Approach" : "Arrival";
}
