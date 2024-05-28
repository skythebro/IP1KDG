document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("upload-form");
    const fileInput = document.getElementById("upload-input");
    const imageElement  = document.getElementById("uploaded-image");
    const resultElement = document.querySelector("output[name='result']");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();
        if (fileInput.files.length) {
            await uploadFile();
            
            form.submit();
        }
    });

    async function uploadFile() {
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
            console.log(error);
            alert("An error occurred while uploading the file.");
        }
    }
});
