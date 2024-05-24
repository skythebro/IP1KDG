import '../css/UserFlowCustom.scss';


window.addEventListener('DOMContentLoaded', (event: Event) => {
    const textElement = document.getElementById('informationText') as HTMLElement;
    if (textElement) {
        const formElement: HTMLFormElement = document.querySelector('form.GoToNext') as HTMLFormElement;
        const timerElement: HTMLElement = document.querySelector('#information-timer') as HTMLElement;
        if (textElement && formElement && timerElement) {
            const text = textElement.innerText;
            const words = text.split(' ').length;
            const readingTime = words * 300; // Average reading speed is 1 word per 300ms
            let timeLeft = Math.ceil(readingTime / 1000); // Convert to seconds and round up
            if (timeLeft < 8) {
                timeLeft = 8; // Minimum time is 8 seconds
            }
            if (timerElement.innerText.length > 1) {
                timeLeft = 120; // 120 seconds for open questions
            }
            // Update the timer text every second
            const timerInterval: NodeJS.Timeout = setInterval(function () {
                // Check if the guide is paused
                const modalContent: HTMLDivElement = document.getElementById('modalContent') as HTMLDivElement;
                if (modalContent && modalContent.classList.contains('pause-modal-content')) {
                    // If the modalContent element has the pause-modal-content class, pause the timer
                } else {
                    timeLeft--;
                    timerElement.innerText = `We gaan verder in: ${timeLeft} seconden`;
                    if (timeLeft <= 0) {
                        clearInterval(timerInterval);
                        formElement.submit();
                    }
                }
                
            }, 1000);
        }
    }
});

if (window.location.pathname.includes('/UserFlow/UserOpenQuestion')) {
    if (sessionStorage.getItem('formSubmitted')) {
        // Disable the textarea
        const userAnswer: HTMLTextAreaElement = document.getElementById('userAnswer') as HTMLTextAreaElement;
        if (userAnswer) {
            userAnswer.disabled = true;
        }
        
        const submitMessage: HTMLParagraphElement = document.getElementById('submitMessage') as HTMLParagraphElement;
        if (submitMessage) {
            // Display the thank you message
            submitMessage.style.display = 'block';
        }
    }
    const questionForm: HTMLFormElement = document.getElementById('questionForm') as HTMLFormElement;
    if (questionForm) {
        questionForm.addEventListener('submit', function(event) {
            // Prevent the default form submission process
            event.preventDefault();
            
            sessionStorage.setItem('formSubmitted', 'true');

            // Submit the form programmatically
            (event.target as HTMLFormElement).submit();
        });
    }

    
}
