document.addEventListener("DOMContentLoaded", function () {
    /*const form = document.getElementById("upload-form");
    const fileInput = document.getElementById("ImageInput");
    const fileError = document.getElementById("file-error");
    const imageElement = document.getElementById("preview");
    const resultElement = document.querySelector("output[name='result']");*/
    const form = document.getElementById("upload-form");
    const fileInput = document.getElementById("upload-input");
    const fileError = document.getElementById("file-error");
    const imageElement = document.getElementById("uploaded-image");
    const resultElement = document.querySelector("output[name='result']");
    console.log("upload.js loaded");
    form.addEventListener("submit", function (event) {
        event.preventDefault(); // Always prevent default form submission

        if (!fileInput.files.length) {
            fileError.style.display = "block"; // Show error message
        } else {
            fileError.style.display = "none"; // Hide error message
            uploadFile();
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
                const responseObject = await response.json();
                imageElement.src = responseObject.url;
                console.log(`Here is the image in the cloud: ${responseObject.url}`);
                alert("Upload succeeded!");
            } else {
                alert("Upload failed!");
            }
        } catch (error) {
            console.error("Error:", error);
            alert("An error occurred while uploading the file.");
        }
    }
});