import * as tf from '@tensorflow/tfjs';
import * as cocoSsd from '@tensorflow-models/coco-ssd';

const demosSection: HTMLElement = document.getElementById('demos') as HTMLElement;
let model: cocoSsd.ObjectDetection | undefined;
const video: HTMLVideoElement = document.getElementById('webcam') as HTMLVideoElement;
const liveView: HTMLElement = document.getElementById('liveView') as HTMLElement;
let children: HTMLElement[] = [];

function hasGetUserMedia() {
    return !!(navigator.mediaDevices &&
        navigator.mediaDevices.getUserMedia);
}

function enableCam(event?: Event) {
    if (!model) {
        console.log('Wait! Model not loaded yet.')
        return;
    }

    if (event) {
        (event.target as HTMLElement).classList.add('removed');
    }


    const constraints = {
        video: true
    };

    video.addEventListener('loadedmetadata', function () {
        const container: HTMLElement = document.getElementById('container') as HTMLElement;
        const liveView: HTMLElement = document.getElementById('liveView') as HTMLElement;
        const questionText: HTMLElement = document.querySelector('.question-text') as HTMLElement;
        const answerOptions: HTMLCollectionOf<HTMLElement> = document.getElementsByClassName('answerOption-div') as HTMLCollectionOf<HTMLElement>;
        const overlay: HTMLElement = document.getElementById('overlay') as HTMLElement;
        const timer: HTMLElement = document.getElementById('timer') as HTMLElement;
        const body: HTMLElement = document.querySelector('body') as HTMLElement;
        body.classList.add('overflow-hidden');

        // Hide the question text and answer options
        overlay.style.width = '100%';
        overlay.style.height = 'auto';
        const screenWidth = window.innerWidth;
        const screenHeight = window.innerHeight;
        // Set the width and height of the container based on the aspect ratio
        liveView.style.width = screenWidth + 'px';
        liveView.style.height = screenHeight + 'px';
        container.style.width = '100%';
        container.style.height = 'auto';

        const numQuestions: HTMLInputElement = document.getElementById('answerOptionCount') as HTMLInputElement;
        const questionType: HTMLInputElement = document.getElementById('questionType') as HTMLInputElement;
        video.style.width = screenWidth + 'px';
        video.style.height = screenHeight + 'px';


        let gridSide: number;
        if (questionType.value === 'Range') {
            gridSide = parseInt(numQuestions.value);
        } else {
            gridSide = Math.ceil(Math.sqrt(parseInt(numQuestions.value)));
        }

        // Create splits based on the number of questions
        for (let i = 0; i < parseInt(numQuestions.value); i++) {
            const split = document.createElement('div');
            split.classList.add('split');
            split.style.width = (screenWidth / gridSide) + 'px'; // Divide the container's width by the grid side
            split.style.height = (screenHeight / gridSide) + 'px'; // Divide the container's height by the grid side

            // Calculate the position of the split element
            const row = Math.floor(i / gridSide);
            const col = i % gridSide;
            split.style.top = (row * parseInt(split.style.height)) + 32 + 'px';
            split.style.left = (col * parseInt(split.style.width)) + 'px';

            // Clone the question text and answer options and append them to the split

            const answerOption = answerOptions[i];
            if (answerOption) {

                answerOption.style.display = 'block';
                answerOption.style.position = 'relative';
                answerOption.style.width = '100%';
                answerOption.style.height = '100%';
                answerOption.classList.add('test' + i)
                answerOption.classList.remove('d-flex');
                const p = answerOption.querySelector('p') as HTMLParagraphElement;
                if (p) {
                    p.style.backgroundColor = 'rgba(255,255,255,0.5)';
                    p.style.position = 'relative';
                    p.style.left = '-15px';
                    if (parseInt(numQuestions.value) / 2 < (i + 1)) {
                        p.style.top = '150px';

                    } else {
                        p.style.top = '0';

                    }
                }

                split.appendChild(answerOption);
            }

            overlay.appendChild(split);

        }

        timer.style.left = (screenWidth / 2) - 30 + 'px';

        const clonedQuestionText = questionText as HTMLElement;
        clonedQuestionText.style.display = 'block';
        overlay.appendChild(clonedQuestionText);


        // const splits: NodeListOf<HTMLElement> = document.querySelectorAll('.split');
        // splits.forEach(split => {
        //     split.style.width = (video.videoWidth / 2) + 'px'; // Half of the container's width
        //     split.style.height = (video.videoHeight / 2) + 'px'; // Half of the container's height
        // });


    });


    navigator.mediaDevices.getUserMedia(constraints).then(function (stream) {
        video.srcObject = stream;
        //video.addEventListener('loadeddata', predictWebcam);
        startTimer('timer', 20);
    });

}

function captureScreenshot() {
    stopTimer();
    const canvas = document.createElement('canvas');
    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;
    const ctx = canvas.getContext('2d')!;

    ctx.drawImage(video, 0, 0, video.videoWidth, video.videoHeight);
    const screenshotImg = document.getElementById('screenshot') as HTMLImageElement;
    screenshotImg.src = canvas.toDataURL('image/png');
    const screenWidth = window.innerWidth;
    const screenHeight = window.innerHeight;
    screenshotImg.style.width = screenWidth + 'px';
    screenshotImg.style.height = screenHeight + 'px';

    // Create a new overlay
    const newOverlay = document.createElement('div');
    newOverlay.id = 'newOverlay';
    newOverlay.style.position = 'absolute';
    newOverlay.style.zIndex = '2'; // Set the z-index to be higher than the camera but lower than the split overlay
    newOverlay.style.width = screenWidth + 'px';
    newOverlay.style.height = screenHeight + 'px';
    newOverlay.style.top = '0';
    newOverlay.style.left = '0';
    newOverlay.style.objectFit = 'cover';
    newOverlay.style.backgroundImage = `url(${screenshotImg.src})`; // Set the background image to the screenshot

    // Append the new overlay to the body or a specific parent element
    document.body.appendChild(newOverlay);
    
    detectInScreenshot();
}

function predictWebcam() {
    model!.detect(video).then(function (predictions) {
        for (let n = 0; n < predictions.length; n++) {
            if (predictions[n].score > 0.50 && predictions[n].class === 'person') {
                const p = document.createElement('p');
                p.innerText = `${predictions[n].class} - with ${Math.round(parseFloat(predictions[n].score.toString()) * 100)}% confidence.`;
                p.style.cssText = `left: ${predictions[n].bbox[0]}px; top: ${predictions[n].bbox[1]}px; width: ${predictions[n].bbox[2] - 10}px;`;

                const highlighter = document.createElement('div');
                highlighter.setAttribute('class', 'highlighter');
                highlighter.style.cssText = `left: ${predictions[n].bbox[0]}px; top: ${predictions[n].bbox[1]}px; width: ${predictions[n].bbox[2]}px; height: ${predictions[n].bbox[3]}px;`;

                liveView.appendChild(highlighter);
                liveView.appendChild(p);

                children.push(highlighter);
                children.push(p);
            }
        }

        window.requestAnimationFrame(predictWebcam);
    });
}

let timerInterval: number | undefined;

function startTimer(elementId: string, time: number = 15, hasElement: boolean = true) {
    timerInterval = window.setInterval(() => {
        const modalContent: HTMLDivElement = document.getElementById('modalContent') as HTMLDivElement;
        if (modalContent && modalContent.classList.contains('pause-modal-content')) {
            
        } else {
            // Otherwise, decrement the timer as usual
            time--;
            if (hasElement) {
                const timerElement = document.getElementById(elementId);
                if (timerElement) {
                    timerElement.innerText = time.toString().padStart(2, '0');
                }
            }
            if (time <= 0) {
                stopTimer();
                if (elementId == 'timer') {
                    captureScreenshot();
                }
                if (elementId == 'timerSubmitForm') {
                    submitForm();
                }
                if (elementId == 'timerBeforeCamera') {
                    enableCam();
                }
            }
        }
        
    }, 1000);
}

function stopTimer() {
    if (timerInterval !== undefined) {
        window.clearInterval(timerInterval);
        timerInterval = undefined;
    }
    // Hide liveView and show screenshotContainer when timer reaches 0
    liveView.style.display = 'none';
    liveView.style.margin = 'auto';
    const screenshotContainer = document.getElementById('screenshotContainer');
    if (screenshotContainer) {
        screenshotContainer.style.display = 'block';
        screenshotContainer.style.margin = 'auto';
    }
}

function detectInScreenshot() {
    //As lang as this code works, we should be able to detect the quadrant in which the person is located in the screenshot, the main issue is with the predictcam function
    const screenshotImg = document.getElementById('screenshot') as HTMLImageElement;
    if (screenshotImg.complete && screenshotImg.naturalHeight !== 0) {
        model!.detect(screenshotImg).then(function (predictions) {
            const canvas = document.createElement('canvas');
            canvas.width = screenshotImg.width;
            canvas.height = screenshotImg.height;
            const ctx = canvas.getContext('2d')!;
            ctx.drawImage(screenshotImg, 0, 0, screenshotImg.width, screenshotImg.height);

            let quadrants: number[] = []; // Array to store quadrants where people are detected

            for (let n = 0; n < predictions.length; n++) {
                if (predictions[n].score > 0.50 && predictions[n].class === 'person') {
                    console.log(predictions[n])
                    const [x, y, width, height] = predictions[n].bbox;

                    ctx.strokeStyle = 'red';
                    ctx.lineWidth = 2;
                    ctx.strokeRect(x, y, width, height);

                    const midX = x + width / 2;
                    const midY = y + height / 2;
                    let quadrant: number = 0;

                    const numQuestions: HTMLInputElement = document.getElementById('answerOptionCount') as HTMLInputElement;
                    console.log("Number of questions: ", numQuestions.value);

                    const numRows = Math.floor(Math.sqrt(parseInt(numQuestions.value)));
                    const numCols = Math.ceil(parseInt(numQuestions.value) / numRows);

                    const cellWidth = screenshotImg.width / numCols;
                    const cellHeight = screenshotImg.height / numRows;
                    
                    // Calculate the row and column based on the mid-point
                    const row = Math.floor(midY / cellHeight);
                    const col = Math.floor((screenshotImg.width - midX) / cellWidth);


                    // Calculate the quadrant based on the row and column

                    console.log("Row: ", row, "Col: ", col, "numCols: ", numCols);  
                    // todo: remove logging

                    quadrant = row * numCols + col + 1;
                    console.log("Quadrant in screenshot: ", quadrant);
                    quadrants.push(quadrant); // Add quadrant to the array
                }
            }

            screenshotImg.src = canvas.toDataURL('image/png');

            // Set the value of the selectedAnswers input field to the quadrants joined by a comma
            const selectedAnswersInput = document.getElementById('selectedAnswers') as HTMLInputElement;
            if (selectedAnswersInput) {
                selectedAnswersInput.value = quadrants.join(',');
            }
            const form: HTMLFormElement = document.querySelector('form') as HTMLFormElement
            console.log(form)
            // todo: remove console logging
            startTimer('timerSubmitForm', 5, false)
        });
    } else {
        setTimeout(detectInScreenshot, 500);
    }
}

function submitForm() {
    const form: HTMLFormElement = document.querySelector('form') as HTMLFormElement;
    form.submit();
}

function initializeModel() {
    if (window.location.pathname.includes(`/UserFlow/FlowNodeView`)) {
        const questionType: HTMLInputElement = document.getElementById('questionType') as HTMLInputElement;

        if (!questionType) return;
        // Disable the camera on open question pages
        if (questionType.value === 'Open') {
            return;
        }

        if (demosSection) {
            tf.setBackend('webgl').then(() => {
                console.log('webgl backend initialized');
            });
            cocoSsd.load().then(function (loadedModel) {
                model = loadedModel;
                demosSection.classList.remove('invisible');

                // Start the webcam after the model is loaded
                if (hasGetUserMedia()) {
                    const questionText: HTMLElement = document.querySelector('.question-text') as HTMLElement;

                    // Create a timer element and timer time
                    const timerValue: number = 20;
                    const timerElement = document.createElement('p');
                    timerElement.classList.add('timer');
                    timerElement.id = 'timerBeforeCamera';
                    timerElement.classList.add('centered-timer');
                    timerElement.innerText = timerValue.toString(); // Initial timer value
                    // Create a message element
                    const messageElement = document.createElement('p');
                    messageElement.innerText = 'Jullie kunnen de vraag beantwoorden binnen:';

                    // Insert the message element before the timer element
                    questionText.insertAdjacentElement('beforebegin', messageElement);

                    // Insert the timer element after the message
                    messageElement.insertAdjacentElement('afterend', timerElement);

                    startTimer('timerBeforeCamera', timerValue)
                } else {
                    console.warn('getUserMedia() is not supported by your browser');
                }
            });

        }
    }
}

window.addEventListener('DOMContentLoaded', (event) => {
    initializeModel();
});
