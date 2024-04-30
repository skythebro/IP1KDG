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

function enableCam(event: Event) {
    if (!model) {
        console.log('Wait! Model not loaded yet.')
        return;
    }


    (event.target as HTMLElement).classList.add('removed');

    const constraints = {
        video: true
    };

    navigator.mediaDevices.getUserMedia(constraints).then(function (stream) {
        video.srcObject = stream;
        video.addEventListener('loadeddata', predictWebcam);
        setTimeout(captureScreenshot, 15000);
    });
}

function captureScreenshot() {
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
        //Todo Fix this code so that the bounding box is drawn at the correct location in all screen sizes!!!
        const videoWidth = video.videoWidth;
        const videoHeight = video.videoHeight;
        const aspectRatio = videoWidth / videoHeight;

        const scaleFactor = document.fullscreenElement ? Math.min(window.innerWidth / videoWidth, window.innerHeight / videoHeight) : liveView.offsetWidth / videoWidth;
        const offsetX = document.fullscreenElement ? (window.innerWidth - videoWidth * scaleFactor) / 2 : 0;
        const offsetY = document.fullscreenElement ? (window.innerHeight - videoHeight * scaleFactor) / 2 : 0;

        for (let n = 0; n < predictions.length; n++) {
            if (predictions[n].score > 0.50 && ['person', 'another object type'].includes(predictions[n].class)) {
                const p = document.createElement('p');
                p.innerText = `${predictions[n].class} - with ${Math.round(parseFloat(predictions[n].score.toString()) * 100)}% confidence.`;

                const highlighter = document.createElement('div');
                highlighter.setAttribute('class', 'highlighter');
                highlighter.style.backgroundColor = 'rgba(255, 0, 0, 0.5)';

                const [x, y, width, height] = predictions[n].bbox;
                const centerX = x + width / 2;
                const centerY = y + height / 2;

                const scaledWidth = width * scaleFactor;
                const scaledHeight = height * scaleFactor;
                const scaledX = (centerX * scaleFactor) + offsetX - (scaledWidth / 2);
                const scaledY = (centerY * scaleFactor) + offsetY - (scaledHeight / 2);

                highlighter.style.cssText = `left: ${scaledX}px; top: ${scaledY}px; width: ${scaledWidth}px; height: ${scaledHeight}px;`;

                p.style.cssText = `left: ${scaledX}px; top: ${scaledY}px; z-index: 1;`;

                liveView.appendChild(highlighter);
                liveView.appendChild(p);

                children.push(highlighter);
                children.push(p);
            }
        }

        window.requestAnimationFrame(predictWebcam);
    });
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

            for (let n = 0; n < predictions.length; n++) {
                if (predictions[n].score > 0.50 && predictions[n].class === 'person') {
                    const [x, y, width, height] = predictions[n].bbox;

                    ctx.strokeStyle = 'red';
                    ctx.lineWidth = 2;
                    ctx.strokeRect(x, y, width, height);

                    const midX = x + width / 2;
                    const midY = y + height / 2;
                    let quadrant;
                    if (midX < screenshotImg.width / 2 && midY < screenshotImg.height / 2) {
                        quadrant = 1;
                    } else if (midX >= screenshotImg.width / 2 && midY < screenshotImg.height / 2) {
                        quadrant = 2;
                    } else if (midX < screenshotImg.width / 2 && midY >= screenshotImg.height / 2) {
                        quadrant = 3;
                    } else if (midX >= screenshotImg.width / 2 && midY >= screenshotImg.height / 2) {
                        quadrant = 4;
                    }
                    console.log("Quadrant in screenshot: ", quadrant);
                }
            }
            
            screenshotImg.src = canvas.toDataURL('image/png');
        });
    } else {
        setTimeout(detectInScreenshot, 500);
    }
}

function initializeModel() {
    if (window.location.pathname === '/Home') {
        tf.setBackend('webgl').then(() => {
            console.log('webgl backend initialized');
        });
        cocoSsd.load().then(function (loadedModel) {
            model = loadedModel;
            demosSection.classList.remove('invisible');
        });
        if (hasGetUserMedia()) {
            const enableWebcamButton: HTMLElement = document.getElementById('webcamButton') as HTMLElement;
            enableWebcamButton.addEventListener('click', enableCam);
        } else {
            console.warn('getUserMedia() is not supported by your browser');
        }
    }
}

window.addEventListener('DOMContentLoaded', (event) => {
    initializeModel();
});
