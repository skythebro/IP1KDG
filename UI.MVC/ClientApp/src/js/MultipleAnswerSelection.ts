const buttons = document.querySelectorAll('.multiple-answer-selection label');

export function changeCheckboxState() {
    buttons.forEach((button) => {
        button.addEventListener('click', (e) => {
            e.preventDefault();
            let checkbox: HTMLInputElement | null;
            checkbox = button.querySelector('input[type="checkbox"]');
            if (checkbox !== null) {
                checkbox.checked = !checkbox.checked;
            }
        });
    });
}