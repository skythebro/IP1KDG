window.onload = () => {
    const selectForm = document.getElementById('themeSelect') as HTMLSelectElement;
    const startButton = document.getElementById('startFlowButton') as HTMLButtonElement;
    const flowTitle = document.getElementById('flowTitle') as HTMLInputElement;
    
    if (startButton) {
        startButton.disabled = true;
    }
    
    if (selectForm) {
        selectForm.addEventListener('change', updateButtonState);
    }
    
    if (flowTitle) {
        flowTitle.addEventListener('input', updateButtonState);
    }
    
    function updateButtonState() {
        const isFormSelected = selectForm && selectForm.value.trim() !== '';
        const isTitleFilled = flowTitle && flowTitle.value.trim() !== '';
        startButton.disabled = !(isFormSelected && isTitleFilled);
    }
};