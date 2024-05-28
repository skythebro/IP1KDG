document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("upload-form") as HTMLFormElement | null;
    const fileInput = document.getElementById("upload-input") as HTMLInputElement | null;
    const imageElement  = document.getElementById("uploaded-image") as HTMLImageElement | null;
    const resultElement = document.querySelector("output[name='result']") as HTMLOutputElement | null;

    if (form && fileInput && resultElement) {
        form.addEventListener("submit", async function (event: Event) {
            event.preventDefault();
            if (fileInput.files && fileInput.files.length > 0) {
                await uploadFile();
                form.submit();
            }
        });
    }

    async function uploadFile(): Promise<void> {
        if (form && resultElement) {
            const formData = new FormData(form);
            try {
                const response = await fetch("/api/Files", {
                    method: "POST",
                    body: formData
                });
                resultElement.value = `Result: ${response.status} ${response.statusText}.`;

                if (response.ok) {
                    alert("Upload succeeded!");
                } else {
                    alert("Upload failed!");
                }
            } catch (error) {
                alert("An error occurred while uploading the file.");
            }
        }
    }
});
