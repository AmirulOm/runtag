(function () {
    const form = document.getElementById("selfie-upload-form");
    if (!form) {
        return;
    }

    const video = document.getElementById("selfie-video");
    const canvas = document.getElementById("selfie-canvas");
    const startBtn = document.getElementById("selfie-start-btn");
    const captureBtn = document.getElementById("selfie-capture-btn");
    const retakeBtn = document.getElementById("selfie-retake-btn");
    const uploadButton = document.getElementById("selfie-upload-btn");
    const errorEl = document.getElementById("selfie-error");
    const successEl = document.getElementById("selfie-success");
    const previewImg = document.getElementById("selfie-preview-img");
    const previewSection = document.getElementById("selfie-preview-section");
    const noSelfieAlert = document.getElementById("no-selfie-message");
    const unsupportedAlert = document.getElementById("camera-unsupported");

    let mediaStream = null;
    let capturedBlob = null;
    let capturedFileName = null;

    const cameraSupported = !!(navigator.mediaDevices && navigator.mediaDevices.getUserMedia);

    const toggleLoading = (isLoading) => {
        if (!uploadButton) {
            return;
        }

        const defaultLabel = uploadButton.querySelector(".default-label");
        const loadingLabel = uploadButton.querySelector(".loading-label");

        uploadButton.disabled = isLoading || !capturedBlob;
        if (defaultLabel && loadingLabel) {
            defaultLabel.classList.toggle("d-none", isLoading);
            loadingLabel.classList.toggle("d-none", !isLoading);
        }
    };

    const updateUploadAvailability = () => {
        if (uploadButton) {
            uploadButton.disabled = !capturedBlob;
        }
    };

    const showError = (message) => {
        if (!errorEl) {
            return;
        }
        errorEl.textContent = message;
        errorEl.classList.remove("d-none");
    };

    const clearMessages = () => {
        if (errorEl) {
            errorEl.textContent = "";
            errorEl.classList.add("d-none");
        }

        if (successEl) {
            successEl.classList.add("d-none");
        }
    };

    const disableCameraUi = () => {
        startBtn?.setAttribute("disabled", "disabled");
        captureBtn?.setAttribute("disabled", "disabled");
        retakeBtn?.setAttribute("disabled", "disabled");
    };

    if (!cameraSupported || !video || !canvas) {
        unsupportedAlert?.classList.remove("d-none");
        disableCameraUi();
        return;
    }

    const canvasToBlob = () => new Promise((resolve, reject) => {
        canvas.toBlob((blob) => {
            if (blob) {
                resolve(blob);
            } else {
                reject(new Error("Unable to capture image. Please try again."));
            }
        }, "image/jpeg", 0.92);
    });

    const stopCamera = () => {
        if (mediaStream) {
            mediaStream.getTracks().forEach((track) => track.stop());
            mediaStream = null;
        }

        if (video) {
            video.pause();
            video.srcObject = null;
        }

        if (startBtn) {
            startBtn.disabled = false;
            startBtn.textContent = "Enable camera";
        }

        if (captureBtn) {
            captureBtn.disabled = true;
        }
    };

    const startCamera = async () => {
        if (!cameraSupported || mediaStream) {
            return;
        }

        try {
            mediaStream = await navigator.mediaDevices.getUserMedia({
                video: {
                    facingMode: "user",
                    width: { ideal: 1280 },
                    height: { ideal: 720 }
                }
            });

            video.srcObject = mediaStream;
            await video.play();
            if (startBtn) {
                startBtn.disabled = true;
                startBtn.textContent = "Camera enabled";
            }

            if (captureBtn) {
                captureBtn.disabled = false;
            }
        } catch (error) {
            mediaStream = null;
            showError("Unable to access the camera. Please allow permissions and try again.");
        }
    };

    const waitForVideoFrame = () => new Promise((resolve, reject) => {
        if (!video) {
            reject(new Error("Video element missing."));
            return;
        }

        if (video.readyState >= 2 && video.videoWidth > 0) {
            resolve();
            return;
        }

        const onLoaded = () => {
            video.removeEventListener("loadeddata", onLoaded);
            video.removeEventListener("error", onError);
            resolve();
        };

        const onError = () => {
            video.removeEventListener("loadeddata", onLoaded);
            video.removeEventListener("error", onError);
            reject(new Error("Unable to read camera frames."));
        };

        video.addEventListener("loadeddata", onLoaded, { once: true });
        video.addEventListener("error", onError, { once: true });
    });

    const captureFrame = async () => {
        clearMessages();

        if (!mediaStream) {
            await startCamera();
            if (!mediaStream) {
                return;
            }
        }

        try {
            await waitForVideoFrame();

            canvas.width = video.videoWidth;
            canvas.height = video.videoHeight;
            const context = canvas.getContext("2d");
            if (!context) {
                throw new Error("Unable to access drawing context.");
            }

            context.drawImage(video, 0, 0, canvas.width, canvas.height);
            capturedBlob = await canvasToBlob();
            capturedFileName = `selfie_${Date.now()}.jpg`;

            const dataUrl = canvas.toDataURL("image/jpeg", 0.92);
            if (previewImg) {
                previewImg.src = dataUrl;
                previewImg.classList.remove("d-none");
            }

            previewSection?.classList.remove("d-none");
            canvas.classList.remove("d-none");
            video.classList.add("d-none");
            retakeBtn?.classList.remove("d-none");
            updateUploadAvailability();
        } catch (error) {
            const message = error instanceof Error ? error.message : "Failed to capture photo.";
            showError(message);
        }
    };

    const retakePhoto = async () => {
        clearMessages();
        capturedBlob = null;
        capturedFileName = null;
        canvas.classList.add("d-none");
        video.classList.remove("d-none");
        retakeBtn?.classList.add("d-none");
        updateUploadAvailability();

        if (!mediaStream) {
            await startCamera();
        }
    };

    const getAntiforgeryToken = () => {
        const tokenField = form.querySelector('input[name="__RequestVerificationToken"]');
        return tokenField ? tokenField.value : "";
    };

    startBtn?.addEventListener("click", () => {
        startCamera();
    });

    captureBtn?.addEventListener("click", () => {
        captureFrame();
    });

    retakeBtn?.addEventListener("click", () => {
        retakePhoto();
    });

    window.addEventListener("beforeunload", () => {
        stopCamera();
    });

    document.addEventListener("visibilitychange", () => {
        if (document.hidden) {
            stopCamera();
        } else if (!mediaStream) {
            startCamera().catch(() => {});
        }
    });

    // Attempt to start the camera automatically for a smoother UX.
    startCamera().catch(() => {
        // ignore – user can start manually
    });

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        clearMessages();

        if (!capturedBlob) {
            showError("Capture a selfie before uploading.");
            return;
        }

        const token = getAntiforgeryToken();
        if (!token) {
            showError("Unable to find antiforgery token.");
            return;
        }

        const headers = {
            "Content-Type": "application/json",
            "RequestVerificationToken": token
        };

        toggleLoading(true);

        try {
            const fileName = capturedFileName || `selfie_${Date.now()}.jpg`;
            const fileType = capturedBlob.type || "image/jpeg";

            const presignResponse = await fetch(form.dataset.presignUrl, {
                method: "POST",
                headers,
                body: JSON.stringify({
                    fileName,
                    contentType: fileType
                })
            });

            if (!presignResponse.ok) {
                throw new Error("Failed to reserve upload slot.");
            }

            const presignData = await presignResponse.json();
            const uploadUrl = presignData.uploadUrl || presignData.UploadUrl;
            const objectKey = presignData.objectKey || presignData.ObjectKey;

            if (!uploadUrl || !objectKey) {
                throw new Error("Storage service returned an invalid response.");
            }

            const uploadResponse = await fetch(uploadUrl, {
                method: "PUT",
                headers: {
                    "Content-Type": fileType
                },
                body: capturedBlob
            });

            if (!uploadResponse.ok) {
                throw new Error("Failed to upload selfie to storage.");
            }

            const completeResponse = await fetch(form.dataset.completeUrl, {
                method: "POST",
                headers,
                body: JSON.stringify({
                    objectKey
                })
            });

            if (!completeResponse.ok) {
                const text = await completeResponse.text();
                throw new Error(text || "Failed to save selfie.");
            }

            const completeData = await completeResponse.json();
            const previewUrl = completeData.previewUrl || completeData.PreviewUrl;

            if (previewImg && previewUrl) {
                previewImg.src = previewUrl;
                previewImg.classList.remove("d-none");
            }

            previewSection?.classList.remove("d-none");
            noSelfieAlert?.classList.add("d-none");
            successEl?.classList.remove("d-none");

            capturedBlob = null;
            capturedFileName = null;
            updateUploadAvailability();
            retakeBtn?.classList.add("d-none");
            video.classList.remove("d-none");
            canvas.classList.add("d-none");
            stopCamera();
        } catch (err) {
            const message = err instanceof Error ? err.message : "Unexpected error while uploading selfie.";
            showError(message);
        } finally {
            toggleLoading(false);
        }
    });
})();
