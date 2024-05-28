window.addEventListener('DOMContentLoaded', () => {
    if (window.location.pathname.includes(`/UserFlow/FlowNodeView`)) {
        const form: HTMLFormElement | null = document.querySelector('#multiQuestionForm');
        if (form !== null) {
            form.addEventListener('submit', (e) => {
                e.preventDefault();

                const selectedAnswers: string[] = [];
                const checkboxes: NodeListOf<HTMLInputElement> = document.querySelectorAll('.answerOption-button input[type="checkbox"]:checked');

                checkboxes.forEach((checkbox) => {
                    selectedAnswers.push(checkbox.value);
                });

                const hiddenInput: HTMLInputElement | null = document.querySelector('#selectedAnswers');
                if (hiddenInput !== null) {
                    hiddenInput.value = selectedAnswers.join(',');
                }

                if ("" !== hiddenInput?.value) {
                    form.submit();
                }
            });
        }
    }
});