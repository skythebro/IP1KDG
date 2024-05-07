import '../css/UserFlowCustom.scss';

window.addEventListener('DOMContentLoaded', (event: Event) => {

    const textElement = document.getElementById('informationText') as HTMLElement;
    if (textElement) {
        const formElement = document.querySelector('form') as HTMLFormElement;
        const timerElement = document.querySelector('#information-timer') as HTMLElement;
        if (textElement && formElement && timerElement) {
            const text = textElement.innerText;
            const words = text.split(' ').length;
            const readingTime = words * 300; // Average reading speed is 1 word per 300ms
            let timeLeft = Math.ceil(readingTime / 1000); // Convert to seconds and round up

            // Update the timer text every second
            const timerInterval = setInterval(function () {
                timeLeft--;
                timerElement.innerText = `We gaan verder in: ${timeLeft} seconden`;
                if (timeLeft <= 0) {
                    clearInterval(timerInterval);
                    formElement.submit();
                }
            }, 1000);
        }
    }
});