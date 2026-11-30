document.addEventListener("DOMContentLoaded", () => {
  // ========================================
  // PLAYER SETUP
  // ========================================

  const playerCount = document.querySelector(".player-count");

  if (playerCount) {
    playerCount.innerHTML = `
            <div class="player-count-header">
                <span>Antal spillere</span>
                <strong>2</strong>
            </div>
        `;
  }

  // ========================================
  // EXPANDABLE MUSEUM MAP
  // ========================================

  const mapCard = document.querySelector(".map-card");
  const mapImage = mapCard?.querySelector("img");

  if (mapCard && mapImage) {
    const mapLink = document.createElement("a");

    mapLink.href = mapImage.src;
    mapLink.target = "_blank";
    mapLink.rel = "noopener noreferrer";

    mapLink.setAttribute(
      "aria-label",
      "Åbn museumskortet i fuld størrelse i en ny fane",
    );

    mapImage.replaceWith(mapLink);

    mapLink.appendChild(mapImage);

    const hint = document.createElement("p");

    hint.className = "map-expand-hint";

    hint.textContent = "Tryk på kortet for at forstørre det.";

    mapCard.insertAdjacentElement("afterend", hint);
  }

  // ========================================
  // MANUAL QR INPUT
  // ========================================

  const scanScreen = document.querySelector(".scan-screen");

  if (scanScreen) {
    const qrInput = scanScreen.querySelector("#qr-code");

    const qrLabel = scanScreen.querySelector('label[for="qr-code"]');

    const qrNote = scanScreen.querySelector(".small-note");

    const submitButton = scanScreen.querySelector(
      'button[name="move"][value="scan"]',
    );

    if (qrInput && qrLabel && submitButton) {
      const details = document.createElement("details");

      details.className = "manual-qr";

      const summary = document.createElement("summary");

      summary.textContent = "Indtast stationskode manuelt";

      const content = document.createElement("div");

      content.className = "manual-qr-content";

      qrLabel.insertAdjacentElement("beforebegin", details);

      details.appendChild(summary);
      details.appendChild(content);

      content.appendChild(qrLabel);
      content.appendChild(qrInput);

      if (qrNote) {
        qrNote.textContent =
          "Indtast koden, der står ved kunstværkets QR-kode.";

        content.appendChild(qrNote);
      }

      content.appendChild(submitButton);

      // Åbn manuel indtastning ved serverfejl.
      if (scanScreen.querySelector(".validation-error")) {
        details.open = true;
      }

      // Åbn indtastningen, hvis scanneren
      // ikke kan sende en fundet kode.
      const cameraStatus = scanScreen.querySelector("#camera-status");

      if (cameraStatus) {
        const observer = new MutationObserver(() => {
          if (cameraStatus.textContent.includes("Tryk på Åbn kunstværk")) {
            details.open = true;
          }
        });

        observer.observe(cameraStatus, {
          childList: true,
          characterData: true,
          subtree: true,
        });
      }

      // Undgå skjulte ugyldige formularfelter.
      qrInput.addEventListener("invalid", () => {
        details.open = true;
      });
    }
  }

  // ========================================
  // QUESTION BUTTON TEXT
  // ========================================

  const alternateButton = document.querySelector(
    '.dialog-screen button[value="alternate"]',
  );

  if (alternateButton) {
    alternateButton.textContent = "Vis et andet spørgsmål";
  }

  // ========================================
  // DIALOG GUIDANCE
  // ========================================

  const dialogReminder = document.querySelector(
    ".dialog-screen .dialog-reminder",
  );

  if (dialogReminder) {
    dialogReminder.textContent =
      "Tag jer god tid og lyt til hinanden. " +
      "I kan altid gå videre uden at svare.";
  }
});
