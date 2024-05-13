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
        // Set the width and height of the container based on the aspect ratio
        liveView.style.width = (video.videoWidth) + 'px';
        liveView.style.height = (video.videoHeight) + 'px';
        container.style.width = (video.videoWidth) + 'px';
        container.style.height = (video.videoHeight) + 'px';

        // Remove existing splits
        const existingSplits = document.querySelectorAll('.split');
        existingSplits.forEach(split => split.remove());

        const numQuestions: HTMLInputElement = document.getElementById('answerOptionCount') as HTMLInputElement;
        const questionType: HTMLInputElement = document.getElementById('questionType') as HTMLInputElement;
        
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
            split.style.width = (video.videoWidth / gridSide) + 'px'; // Divide the container's width by the grid side
            split.style.height = (video.videoHeight / gridSide) + 'px'; // Divide the container's height by the grid side

            // Calculate the position of the split element
            const row = Math.floor(i / gridSide);
            const col = i % gridSide;
            split.style.top = (row * parseInt(split.style.height)) + 'px';
            split.style.left = (col * parseInt(split.style.width)) + 'px';

            liveView.appendChild(split);
        }

        

        // const splits: NodeListOf<HTMLElement> = document.querySelectorAll('.split');
        // splits.forEach(split => {
        //     split.style.width = (video.videoWidth / 2) + 'px'; // Half of the container's width
        //     split.style.height = (video.videoHeight / 2) + 'px'; // Half of the container's height
        // });


    });

    navigator.mediaDevices.getUserMedia(constraints).then(function (stream) {
        video.srcObject = stream;
        video.addEventListener('loadeddata', predictWebcam);
        startTimer();
        setTimeout(captureScreenshot, 5000);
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

    detectInScreenshot();
}

function predictWebcam() {
    model!.detect(video).then(function (predictions) {
        for (let i = 0; i < children.length; i++) {
            liveView.removeChild(children[i]);
        }
        children.splice(0);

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

let timer = 5; // Set the initial time here
let timerInterval: number | undefined;

function startTimer() {
    timerInterval = window.setInterval(() => {
        timer--;
        const timerElement = document.getElementById('timer');
        if (timerElement) {
            timerElement.innerText = timer.toString().padStart(2, '0');
        }
        if (timer <= 0) {
            stopTimer();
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
                    const [x, y, width, height] = predictions[n].bbox;

                    ctx.strokeStyle = 'red';
                    ctx.lineWidth = 2;
                    ctx.strokeRect(x, y, width, height);

                    const midX = x + width / 2;
                    const midY = y + height / 2;
                    let quadrant: number = 0;

                    const numQuestions: HTMLInputElement = document.getElementById('answerOptionCount') as HTMLInputElement;
                    const gridSide = Math.ceil(Math.sqrt(parseInt(numQuestions.value)));
                    const questionWidth = screenshotImg.width / gridSide;
                    const questionHeight = screenshotImg.height / gridSide;

                    // Calculate the row and column based on the mid-point
                    const row = Math.floor(midY / questionHeight);
                    const col = Math.floor(midX / questionWidth);

                    // Calculate the quadrant based on the row and column
                    quadrant = row * gridSide + col + 1;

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
            const form: HTMLFormElement = document.querySelector('form') as HTMLFormElement;
            form.submit();
        });
    } else {
        setTimeout(detectInScreenshot, 500);
    }
}

function initializeModel() {
    if (window.location.pathname.includes(`/UserFlow/FlowNodeView`)) {
        const questionType: HTMLInputElement = document.getElementById('questionType') as HTMLInputElement;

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
                    enableCam();
                } else {
                    console.warn('getUserMedia() is not supported by your browser');
                }
            });

            const container: HTMLElement = document.getElementById('container') as HTMLElement;
            container.style.display = 'flex';
            container.style.flexDirection = 'column';
            container.style.alignItems = 'center';
            container.style.justifyContent = 'center';
        }
    }
}

window.addEventListener('DOMContentLoaded', (event) => {
    initializeModel();
});
