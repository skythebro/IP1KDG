function showNoteText(selectElement: HTMLSelectElement) {
    const selectedOption = selectElement.options[selectElement.selectedIndex];
    const noteTextArea = document.getElementById('noteTextArea') as HTMLTextAreaElement;

    // Split the selected option text by the space character and remove the last element (the unique identifier)
    const noteTextParts = selectedOption.text.split(' ');
    noteTextParts.pop();
    const noteText = noteTextParts.join(' ');

    noteTextArea.value = noteText;
}

document.addEventListener('DOMContentLoaded', (event) => {
    const selectElement = document.getElementById('noteDropdown') as HTMLSelectElement;
    const selectedOption = selectElement.options[selectElement.selectedIndex];
    const noteTextArea = document.getElementById('noteTextArea') as HTMLTextAreaElement;

    const noteTextParts = selectedOption.text.split(' ');
    noteTextParts.pop();
    const noteText = noteTextParts.join(' ');
    noteTextArea.value = noteText;
});



function setFlowId(value: string) {
    const startFlowFormFlowId = document.getElementById('startFlowFormFlowId') as HTMLInputElement;
    const editNoteFormFlowId = document.getElementById('editNoteFormFlowId') as HTMLInputElement;

    if (startFlowFormFlowId && editNoteFormFlowId) {
        startFlowFormFlowId.value = value;
        editNoteFormFlowId.value = value;
    } else {
        console.error("One or both elements not found.");
    }
}

document.addEventListener('DOMContentLoaded', (event) => {
    const flowDropdown = document.getElementById('flowDropdown') as HTMLSelectElement;
    if (flowDropdown && flowDropdown.options.length > 0) {
        setFlowId(flowDropdown.options[flowDropdown.selectedIndex].value);
    } else {
        console.error("Flow dropdown not found or has no options.");
    }
});

