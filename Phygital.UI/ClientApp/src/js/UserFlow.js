import '../css/UserFlowCustom.scss';

window.addEventListener('DOMContentLoaded', (event) => {

    const textElement = document.getElementById('informationText');
    if (textElement) {
        const formElement = document.querySelector('form');
        const timerElement = document.querySelector('#information-timer');
        console.log("UserFlow.js loaded")
        if (textElement && formElement && timerElement) {
            console.log("all elements found")
            const text = textElement.innerText;
            const words = text.split(' ').length;
            const readingTime = words * 300; // Average reading speed is 1 word per 300ms
            let timeLeft = Math.ceil(readingTime / 1000); // Convert to seconds and round up
            
            // Update the timer text every second
            const timerInterval = setInterval(function () {
                console.log("timer tick")
                timeLeft--;
                timerElement.innerText = `We gaan verder in: ${timeLeft} seconden`;
                if (timeLeft <= 0) {
                    console.log("timer done")
                    clearInterval(timerInterval);
                    formElement.submit();
                }
            }, 1000);
        }
    }
});