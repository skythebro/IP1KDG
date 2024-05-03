window.addEventListener('DOMContentLoaded', (event) => {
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

                // Set the value of the hidden input field to the selected choice IDs
                const hiddenInput: HTMLInputElement | null = document.querySelector('#selectedAnswers');
                console.log(hiddenInput);
                if (hiddenInput !== null) {
                    hiddenInput.value = selectedAnswers.join(',');
                }

                // Submit the form
                if ("" !== hiddenInput?.value) {
                    console.log("Submitting form: "+ hiddenInput?.value)
                    form.submit();
                }
            });
        }
    }
});