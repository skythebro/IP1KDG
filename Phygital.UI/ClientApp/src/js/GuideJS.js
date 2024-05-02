function showNoteText(selectElement) {
    var selectedOption = selectElement.options[selectElement.selectedIndex];
    var noteTextArea = document.getElementById('noteTextArea');

    // Find the index of the last occurrence of ' ('
    var delimiterIndex = selectedOption.text.lastIndexOf(' (');

    // Extract the text before the delimiter index
    noteTextArea.value = selectedOption.text.slice(0, delimiterIndex).trim();
}

document.addEventListener('DOMContentLoaded', (event) => {
    var selectElement = document.getElementById('noteDropdown');
    if (selectElement) {
        selectElement.onchange = () => showNoteText(selectElement);
        showNoteText(selectElement);
    }
});


window.onload = function () {
    if (window.location.pathname.includes('GuideNotes') || window.location.pathname.includes('GuideEditNotes')) {
        var select = document.getElementsByClassName('longDropdown')[0];
        for (var i = 0; i < select.options.length; i++) {
            var option = select.options[i];
            if (option.text.length > 50) {
                option.text = option.text.substring(0, 50) + '...';
            }
        }
    }
}