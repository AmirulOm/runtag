// Handles client-side folder upload for photographer photos using S3 pre-signed URLs.

window.Runtag = window.Runtag || {};
window.Runtag.PhotographerUpload = (function () {
    async function uploadFolder(options) {
        const {
            fileInput,
            eventId,
            presignUrl,
            log,
            onProgress,
            onComplete,
            onError
        } = options;

    const files = Array.from(fileInput.files || []);
        if (!files.length) {
            log && log('No files selected for upload.');
            return;
        }

        if (!eventId) {
            onError && onError('Event is required before uploading.');
            return;
        }

        try {
            console.log("test endpoint")

            const testResponse = await fetch('/Photographer/Photos?handler=Test', {
                method: 'GET',
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });
            // 1) Ask backend for a batch of pre-signed URLs for these files.
            const payload = {
                eventId: eventId,
                files: files.map(f => ({
                    fileName: f.name,
                    relativePath: f.name,
                    contentType: f.type || 'application/octet-stream'
                }))
            };

            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const antiForgeryToken = tokenInput ? tokenInput.value : null;

            console.log ('presign url:', presignUrl);
            console.log ('payload:', payload);
            console.log ('antiForgeryToken:', antiForgeryToken);
            const presignResponse = await fetch(presignUrl, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                    'RequestVerificationToken': antiForgeryToken
                },
                body: JSON.stringify(payload)
            });

            if (!presignResponse.ok) {
                console.log(presignResponse)
                throw new Error('Failed to get pre-signed URLs from server.');
                
            }

            const presignData = await presignResponse.json();

            if (!Array.isArray(presignData.files)) {
                throw new Error('Invalid pre-signed URL response from server.');
            }

            // Map relativePath -> { uploadUrl, storageKey }
            const map = new Map();
            presignData.files.forEach(item => {
                map.set(item.relativePath, item);
            });

            // 2) Upload each file directly to S3 via its pre-signed URL.
            let uploaded = 0;
            const completed = [];
            for (const file of files) {
                const rel = file.name;
                const entry = map.get(rel);
                if (!entry) {
                    log && log(`No pre-signed URL for ${rel}, skipping.`);
                    continue;
                }

                log && log(`Uploading ${rel} ...`);
                console.log(file)
                const res = await fetch(entry.uploadUrl, {
                    method: 'PUT',
                    headers: {
                        'Content-Type': file.type || 'application/octet-stream'
                    },
                    body: file
                });

                if (!res.ok) {
                    log && log(`Failed to upload ${rel} (status ${res.status}). ${await res.text()}`);
                    continue;
                }

                uploaded++;
                completed.push({
                    fileName: file.name,
                    relativePath: rel,
                    storageKey: entry.storageKey
                });

                onProgress && onProgress({ uploaded, total: files.length, file: rel, storageKey: entry.storageKey });
            }

            // 3) Notify backend about successfully uploaded files so it can persist Photo rows.
            if (completed.length && options.completeUrl) {
                try {
                    const completePayload = {
                        eventId: eventId,
                        files: completed
                    };

                    const completeRes = await fetch(options.completeUrl, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            'X-Requested-With': 'XMLHttpRequest',
                            'RequestVerificationToken': antiForgeryToken
                        },
                        body: JSON.stringify(completePayload)
                    });

                    if (!completeRes.ok) {
                        log && log('Failed to persist uploaded photos to server.');
                    } else {
                        const completeData = await completeRes.json();
                        log && log('Persisted photos: ' + (completeData.createdCount || 0));
                    }
                } catch (e) {
                    console.error(e);
                    log && log('Error while notifying server about completed uploads.');
                }
            }

            onComplete && onComplete({ uploaded, total: files.length });
        } catch (err) {
            console.error(err);
            onError && onError(err.message || 'Unexpected error during upload.');
        }
    }

    return {
        uploadFolder
    };
})();
