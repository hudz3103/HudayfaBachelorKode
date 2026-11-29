document.addEventListener("DOMContentLoaded", () => {
  const scanScreen = document.querySelector(".scan-screen");
  const qrInput = document.querySelector("#qr-code");

  const submitButton = scanScreen?.querySelector(
    'button[name="move"][value="scan"]',
  );

  if (!scanScreen || !qrInput || !submitButton) {
    return;
  }

  const form = scanScreen.closest("form");
  const placeholder = scanScreen.querySelector(".scan-placeholder");

  if (!form || !placeholder) {
    return;
  }

  // Opret kameraets brugergrænseflade.
  const scannerPanel = document.createElement("div");

  scannerPanel.className = "scanner-panel";

  scannerPanel.innerHTML = `
        <div id="qr-reader" hidden></div>

        <p id="camera-status" role="status" aria-live="polite">
            Åbn kameraet for at scanne QR-koden.
        </p>

        <button type="button" id="start-camera">
            Åbn kamera
        </button>

        <button type="button"
                id="stop-camera"
                class="secondary"
                hidden>
            Luk kamera
        </button>
    `;

  placeholder.replaceWith(scannerPanel);

  const reader = document.querySelector("#qr-reader");
  const status = document.querySelector("#camera-status");
  const startButton = document.querySelector("#start-camera");
  const stopButton = document.querySelector("#stop-camera");

  let scanner = null;
  let running = false;
  let busy = false;
  let submitting = false;

  const validCodes = ["TALOMDET-01", "TALOMDET-02", "TALOMDET-03"];

  function updateButtons() {
    startButton.hidden = running;
    stopButton.hidden = !running;

    startButton.disabled = busy || submitting;
    stopButton.disabled = busy || submitting;
  }

  // Stop kameraet og frigiv kameraadgangen.
  async function stopCamera() {
    if (scanner && running) {
      await scanner.stop();

      running = false;

      scanner.clear();
    }

    reader.hidden = true;

    updateButtons();
  }

  // Håndter en genkendt QR-kode.
  async function onScanSuccess(decodedText) {
    if (submitting || busy || !running) {
      return;
    }

    const code = decodedText.trim().toUpperCase();

    // Afvis QR-koder, som ikke tilhører spillet.
    if (!validCodes.includes(code)) {
      status.textContent = "Denne QR-kode tilhører ikke Tal Om Det.";

      return;
    }

    submitting = true;

    updateButtons();

    status.textContent = "QR-koden er fundet!";

    qrInput.value = code;

    try {
      await stopCamera();

      // Send stationskoden til den eksisterende C#-backend.
      form.requestSubmit(submitButton);
    } catch (error) {
      submitting = false;

      status.textContent = "Koden er fundet. Tryk på Åbn kunstværk.";

      updateButtons();
    }
  }

  // Start kameraet.
  async function startCamera() {
    if (running || busy || submitting) {
      return;
    }

    if (!window.isSecureContext) {
      status.textContent = "Kameraadgang kræver HTTPS eller localhost.";

      return;
    }

    if (typeof Html5Qrcode === "undefined") {
      status.textContent =
        "QR-scanneren kunne ikke indlæses. " + "Indtast stationskoden manuelt.";

      return;
    }

    busy = true;

    updateButtons();

    status.textContent = "Åbner kameraet...";

    reader.hidden = false;

    try {
      scanner = new Html5Qrcode("qr-reader", {
        formatsToSupport: [Html5QrcodeSupportedFormats.QR_CODE],
      });

      await scanner.start(
        {
          facingMode: "environment",
        },

        {
          fps: 10,

          qrbox: (width, height) => {
            const size = Math.floor(Math.min(width, height) * 0.7);

            return {
              width: size,
              height: size,
            };
          },
        },

        onScanSuccess,

        () => {
          // Fortsæt med at lede efter en QR-kode.
        },
      );

      running = true;

      status.textContent = "Hold kameraet foran Tal Om Det QR-koden.";
    } catch (error) {
      running = false;

      reader.hidden = true;

      status.textContent =
        "Kameraet kunne ikke åbnes. Kontrollér " +
        "kameraadgangen, eller indtast koden manuelt.";
    } finally {
      busy = false;

      updateButtons();
    }
  }

  startButton.addEventListener("click", startCamera);

  stopButton.addEventListener("click", async () => {
    try {
      await stopCamera();

      status.textContent = "Kameraet er lukket.";
    } catch (error) {
      status.textContent = "Kameraet kunne ikke lukkes korrekt.";
    }
  });

  // Frigiv kameraet, når brugeren forlader siden.
  window.addEventListener("pagehide", () => {
    if (scanner && running) {
      scanner.stop().catch(() => {});
    }
  });

  // Opdater den tidligere midlertidige hjælpetekst.
  const note = scanScreen.querySelector(".small-note");

  if (note) {
    note.textContent =
      "Hvis kameraet ikke virker, kan I indtaste " + "stationskoden manuelt.";
  }
});
