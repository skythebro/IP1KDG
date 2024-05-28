import '../css/UserFlowCustom.scss';


window.addEventListener('DOMContentLoaded', () => {
    const textElement = document.getElementById('informationText') as HTMLElement;
    if (textElement) {
        const formElement: HTMLFormElement = document.querySelector('form.GoToNext') as HTMLFormElement;
        const timerElement: HTMLElement = document.querySelector('#information-timer') as HTMLElement;
        if (textElement && formElement && timerElement) {
            const text = textElement.innerText;
            const words = text.split(' ').length;
            const readingTime = words * 300; 
            let timeLeft = Math.ceil(readingTime / 1000); 
            if (timeLeft < 8) {
                timeLeft = 8;
            }
            if (timerElement.innerText.length > 1) {
                timeLeft = 120; 
            }
            const timerInterval: NodeJS.Timeout = setInterval(function () {
                
                const modalContent: HTMLDivElement = document.getElementById('modalContent') as HTMLDivElement;
                if (modalContent && modalContent.classList.contains('pause-modal-content')) {
                   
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

const answerNodesElement: HTMLInputElement = document.getElementById('answerNodesTS') as HTMLInputElement;
if (answerNodesElement) {
    let answerNodes: [] = JSON.parse(answerNodesElement.value);
    const volume: HTMLInputElement = document.getElementById('volume') as HTMLInputElement;
    if (volume) {
        volume.addEventListener('input', function () {
            updateAnswerOptionId(parseInt(this.value), answerNodes);
        });
    }
}


function updateAnswerOptionId(value: number, answerNodes: any[]) {
    const answerOptionElement: HTMLInputElement = document.getElementById('answerOptionId') as HTMLInputElement;
    const rangeValueElement: HTMLSpanElement = document.getElementById('rangeValue') as HTMLSpanElement;
    if (answerOptionElement && rangeValueElement) {
        answerOptionElement.value = answerNodes[value].Id;
        rangeValueElement.innerText = answerNodes[value].Value;
    }
    
}


if (window.location.pathname.includes('/UserFlow/UserOpenQuestion')) {
    if (sessionStorage.getItem('formSubmitted')) {
       
        const userAnswer: HTMLTextAreaElement = document.getElementById('userAnswer') as HTMLTextAreaElement;
        if (userAnswer) {
            userAnswer.disabled = true;
        }
        
        const submitMessage: HTMLParagraphElement = document.getElementById('submitMessage') as HTMLParagraphElement;
        if (submitMessage) {
            
            submitMessage.style.display = 'block';
        }
    }
    const questionForm: HTMLFormElement = document.getElementById('questionForm') as HTMLFormElement;
    if (questionForm) {
        questionForm.addEventListener('submit', function(event) {
            
            event.preventDefault();
            
            sessionStorage.setItem('formSubmitted', 'true');

            
            (event.target as HTMLFormElement).submit();
        });
    }

    
}
