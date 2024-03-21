window.onload = () => {
    const selectForm = document.getElementById('themeSelect') as HTMLSelectElement;
    const startButton = document.getElementById('startFlowButton') as HTMLButtonElement;

    selectForm.addEventListener('change', function() {
        if (this.value) {
            startButton.disabled = false;
        } else {
            startButton.disabled = true;
        }
    });
};