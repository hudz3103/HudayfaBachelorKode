document.addEventListener("DOMContentLoaded", () => {
  // ========================================
  // PLAYER SETUP
  // ========================================

  const setupScreen = document.querySelector(".setup-screen");

  if (setupScreen) {
    const countInput = setupScreen.querySelector("#player-count-value");

    const countButtons = Array.from(
      setupScreen.querySelectorAll(".player-count-option"),
    );

    const playerGroups = Array.from(
      setupScreen.querySelectorAll(".player-input-group"),
    );

    const nextButton = setupScreen.querySelector("#setup-next");

    let selectedCount = Number(countInput.value);

    function validatePlayers() {
      const activePlayers = playerGroups.slice(0, selectedCount);

      const valid = activePlayers.every((group) => {
        const input = group.querySelector("input");

        return input.value.trim().length > 0 && input.value.length <= 30;
      });

      nextButton.disabled = !valid;
    }

    function updatePlayerCount(count) {
      selectedCount = Math.max(2, Math.min(4, count));

      countInput.value = selectedCount;

      countButtons.forEach((button) => {
        const selected = Number(button.dataset.count) === selectedCount;

        button.classList.toggle("selected", selected);

        button.setAttribute("aria-pressed", String(selected));
      });

      playerGroups.forEach((group, index) => {
        const visible = index < selectedCount;

        const input = group.querySelector("input");

        group.hidden = !visible;

        input.disabled = !visible;

        input.required = visible;
      });

      validatePlayers();
    }

    countButtons.forEach((button) => {
      button.addEventListener("click", () => {
        updatePlayerCount(Number(button.dataset.count));
      });
    });

    playerGroups.forEach((group) => {
      const input = group.querySelector("input");

      input.addEventListener("input", validatePlayers);
    });

    updatePlayerCount(selectedCount);
  }

  // ========================================
  // MUSEUM MAP MODAL
  // ========================================

  const mapCard = document.querySelector(".map-card");
  const mapImage = mapCard?.querySelector("img");

  if (mapCard && mapImage) {
    const mapButton = document.createElement("button");

    mapButton.type = "button";
    mapButton.className = "map-open-button";

    mapButton.setAttribute("aria-label", "Forstør museumskortet");

    mapButton.setAttribute("aria-haspopup", "dialog");

    mapImage.replaceWith(mapButton);

    mapButton.appendChild(mapImage);

    // Instruktion under museumskortet.

    const hint = document.createElement("p");

    hint.className = "map-expand-hint";

    hint.textContent = "Tryk på kortet for at forstørre det.";

    mapCard.insertAdjacentElement("afterend", hint);

    // Opret modal.

    const mapDialog = document.createElement("dialog");

    mapDialog.className = "museum-map-dialog";

    mapDialog.setAttribute("aria-labelledby", "museum-map-title");

    mapDialog.innerHTML = `
            <div class="map-modal-content">

                <header class="map-modal-header">

                    <h2 id="museum-map-title">
                        Museumskort
                    </h2>

                    <button
                        type="button"
                        class="map-close-icon"
                        aria-label="Luk museumskortet"
                        autofocus>
                        ×
                    </button>

                </header>

                <div
                    class="map-viewport"
                    tabindex="0"
                    aria-label="Forstørret museumskort">

                    <div class="map-image-stage"></div>

                </div>

                <div class="map-modal-footer">

                    <div class="map-zoom-controls">

                        <button
                            type="button"
                            class="map-zoom-out"
                            aria-label="Zoom ud">
                            −
                        </button>

                        <span
                            class="map-zoom-value"
                            aria-live="polite">
                            100 %
                        </span>

                        <button
                            type="button"
                            class="map-zoom-in"
                            aria-label="Zoom ind">
                            +
                        </button>

                    </div>

                    <p class="map-modal-hint">
                        Brug + og − til at zoome.
                        Når kortet er forstørret,
                        kan du flytte det med fingeren.
                    </p>

                    <button
                        type="button"
                        class="map-close-button">
                        Luk kortet
                    </button>

                </div>

            </div>
        `;

    document.body.appendChild(mapDialog);

    const viewport = mapDialog.querySelector(".map-viewport");

    const stage = mapDialog.querySelector(".map-image-stage");

    const zoomIn = mapDialog.querySelector(".map-zoom-in");

    const zoomOut = mapDialog.querySelector(".map-zoom-out");

    const zoomValue = mapDialog.querySelector(".map-zoom-value");

    const closeIcon = mapDialog.querySelector(".map-close-icon");

    const closeButton = mapDialog.querySelector(".map-close-button");

    // Genbrug det eksisterende billede.

    const enlargedImage = document.createElement("img");

    enlargedImage.src = mapImage.src;

    enlargedImage.alt = mapImage.alt || "Museumskort";

    enlargedImage.draggable = false;

    stage.appendChild(enlargedImage);

    // ========================================
    // MAP ZOOM
    // ========================================

    let zoom = 1;
    let baseWidth = 0;
    let baseHeight = 0;

    const minZoom = 1;
    const maxZoom = 3;
    const zoomStep = 0.5;

    function updateZoom(preserveCenter = true) {
      const oldWidth = stage.offsetWidth || 1;
      const oldHeight = stage.offsetHeight || 1;

      const centerX =
        (viewport.scrollLeft + viewport.clientWidth / 2) / oldWidth;

      const centerY =
        (viewport.scrollTop + viewport.clientHeight / 2) / oldHeight;

      const imageWidth = baseWidth * zoom;
      const imageHeight = baseHeight * zoom;

      stage.style.width = `${Math.max(viewport.clientWidth, imageWidth)}px`;

      stage.style.height = `${Math.max(viewport.clientHeight, imageHeight)}px`;

      enlargedImage.style.width = `${imageWidth}px`;

      enlargedImage.style.height = `${imageHeight}px`;

      zoomValue.textContent = `${Math.round(zoom * 100)} %`;

      zoomOut.disabled = zoom <= minZoom;
      zoomIn.disabled = zoom >= maxZoom;

      if (preserveCenter) {
        viewport.scrollLeft =
          centerX * stage.offsetWidth - viewport.clientWidth / 2;

        viewport.scrollTop =
          centerY * stage.offsetHeight - viewport.clientHeight / 2;
      } else {
        viewport.scrollLeft = 0;
        viewport.scrollTop = 0;
      }
    }

    function fitImage() {
      if (
        !mapDialog.open ||
        !enlargedImage.naturalWidth ||
        !enlargedImage.naturalHeight
      ) {
        return;
      }

      const scale = Math.min(
        viewport.clientWidth / enlargedImage.naturalWidth,

        viewport.clientHeight / enlargedImage.naturalHeight,
      );

      baseWidth = enlargedImage.naturalWidth * scale;

      baseHeight = enlargedImage.naturalHeight * scale;

      zoom = 1;

      updateZoom(false);
    }

    zoomIn.addEventListener("click", () => {
      zoom = Math.min(maxZoom, zoom + zoomStep);

      updateZoom();
    });

    zoomOut.addEventListener("click", () => {
      zoom = Math.max(minZoom, zoom - zoomStep);

      updateZoom();
    });

    // ========================================
    // OPEN AND CLOSE MODAL
    // ========================================

    function openMap() {
      if (mapDialog.open) {
        return;
      }

      mapDialog.showModal();

      document.body.classList.add("map-modal-open");

      requestAnimationFrame(fitImage);
    }

    function closeMap() {
      if (mapDialog.open) {
        mapDialog.close();
      }
    }

    mapButton.addEventListener("click", openMap);

    closeIcon.addEventListener("click", closeMap);

    closeButton.addEventListener("click", closeMap);

    // Luk ved tryk uden for modalen.

    mapDialog.addEventListener("click", (event) => {
      if (event.target === mapDialog) {
        closeMap();
      }
    });

    // Gendan siden ved lukning,
    // også hvis brugeren trykker Escape.

    mapDialog.addEventListener("close", () => {
      document.body.classList.remove("map-modal-open");

      zoom = 1;

      viewport.scrollLeft = 0;
      viewport.scrollTop = 0;

      mapButton.focus({
        preventScroll: true,
      });
    });

    enlargedImage.addEventListener("load", fitImage);

    window.addEventListener("resize", fitImage);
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
