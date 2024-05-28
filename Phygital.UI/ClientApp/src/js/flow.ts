window.onload = () => {
    const selectForm = document.getElementById('themeSelect') as HTMLSelectElement;
    const startButton = document.getElementById('startFlowButton') as HTMLButtonElement;
    const flowTitle = document.getElementById('flowTitle') as HTMLInputElement;
    const deleteFlowButton = document.getElementById('deleteFlowButton') as HTMLButtonElement;

    if (deleteFlowButton) {
        deleteFlowButton.addEventListener('click', confirmDelete);
    }

    function confirmDelete() {
        return confirm("Ben je zeker dat je deze flow wilt verwijderen?");
    }
    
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