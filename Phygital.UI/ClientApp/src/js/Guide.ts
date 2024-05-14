function showNoteText(selectElement: HTMLSelectElement): void {
    const selectedOption = selectElement.options[selectElement.selectedIndex];
    const noteTextArea = document.getElementById('noteTextArea') as HTMLTextAreaElement;

    // Find the index of the last occurrence of ' ('
    const delimiterIndex = selectedOption.text.lastIndexOf(' (');

    // Extract the text before the delimiter index
    noteTextArea.value = selectedOption.text.slice(0, delimiterIndex).trim();
}

document.addEventListener('DOMContentLoaded', (event) => {
    const selectElement = document.getElementById('noteDropdown') as HTMLSelectElement;
    if (selectElement) {
        selectElement.onchange = () => showNoteText(selectElement);
        showNoteText(selectElement);
    }
});

window.onload = function (): void {
    if (window.location.pathname.includes('GuideNotes') || window.location.pathname.includes('GuideEditNotes')) {
        const select = document.getElementsByClassName('longDropdown')[0] as HTMLSelectElement;
        for (let i = 0; i < select.options.length; i++) {
            const option = select.options[i];
            if (option.text.length > 50) {
                option.text = option.text.substring(0, 50) + '...';
            }
        }
    }
}