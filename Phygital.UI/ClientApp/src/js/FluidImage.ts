document.getElementById('ImageInput')?.addEventListener('change', function(event) {
    const fileInput = event.target as HTMLInputElement;
    if (fileInput.files) {
        const file = fileInput.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function() {
                const imagePreview = document.getElementById('preview') as HTMLImageElement;
                if (imagePreview) {
                    imagePreview.src = reader.result as string;
                }
            };
            reader.readAsDataURL(file);
        }
    }
});