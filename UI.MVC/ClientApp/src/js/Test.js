import * as tf from '@tensorflow/tfjs';
import * as cocoSsd from '@tensorflow-models/coco-ssd';


if (window.location.pathname === '/Home') {
    tf.setBackend('webgl').then(() => {
        console.log('webgl backend initialized');
    })
    const demosSection = document.getElementById('demos');

    var model = undefined;


    cocoSsd.load().then(function (loadedModel) {
        model = loadedModel;
        // Show demo section now model is ready to use.
        demosSection.classList.remove('invisible');
    });


   


const video = document.getElementById('webcam');
const liveView = document.getElementById('liveView');


function hasGetUserMedia() {
    return !!(navigator.mediaDevices &&
        navigator.mediaDevices.getUserMedia);
}


var children = [];


if (hasGetUserMedia()) {
    const enableWebcamButton = document.getElementById('webcamButton');
    enableWebcamButton.addEventListener('click', enableCam);
} else {
    console.warn('getUserMedia() is not supported by your browser');
}


function enableCam(event) {
    if (!model) {
        console.log('Wait! Model not loaded yet.')
        return;
    }


    event.target.classList.add('removed');


    const constraints = {
        video: true
    };


    navigator.mediaDevices.getUserMedia(constraints).then(function (stream) {
        video.srcObject = stream;
        video.addEventListener('loadeddata', predictWebcam);
    });
}


function predictWebcam() {

    model.detect(video).then(function (predictions) {

        for (let i = 0; i < children.length; i++) {
            liveView.removeChild(children[i]);
        }
        children.splice(0);


        for (let n = 0; n < predictions.length; n++) {

            if (predictions[n].score > 0.66 && predictions[n].class === 'person') {
                const [x, y, width, height] = predictions[n].bbox;
                const midX = x + width / 2;
                const midY = y + height / 2;
                
                //ToDo - Add logic to anwser the question based on the position of the person
                if (midX < video.videoWidth / 2 && midY < video.videoHeight / 2) {
                    console.log('Person is in quadrant 1');
                    // Trigger action for answer 1
                } else if (midX >= video.videoWidth / 2 && midY < video.videoHeight / 2) {
                    console.log('Person is in quadrant 2');
                    // Trigger action for answer 2
                } else if (midX < video.videoWidth / 2 && midY >= video.videoHeight / 2) {
                    console.log('Person is in quadrant 3');
                    // Trigger action for answer 3
                } else if (midX >= video.videoWidth / 2 && midY >= video.videoHeight / 2) {
                    console.log('Person is in quadrant 4');
                    // Trigger action for answer 4
                }
                const coordElement = document.getElementById('coord');
                coordElement.innerText = `Detected ${predictions[n].class} at middle point (${midX}, ${midY}) with dimensions ${width}x${height} and confidence ${predictions[n].score}`;

                const p = document.createElement('p');
                p.innerText = predictions[n].class + ' - with '
                    + Math.round(parseFloat(predictions[n].score) * 100)
                    + '% confidence.';

                p.style = 'left: ' + predictions[n].bbox[0] + 'px;' +
                    'top: ' + predictions[n].bbox[1] + 'px;' +
                    'width: ' + (predictions[n].bbox[2] - 10) + 'px;';


                const highlighter = document.createElement('div');
                highlighter.setAttribute('class', 'highlighter');
                highlighter.style = 'left: ' + predictions[n].bbox[0] + 'px; top: '
                    + predictions[n].bbox[1] + 'px; width: '
                    + predictions[n].bbox[2] + 'px; height: '
                    + predictions[n].bbox[3] + 'px;';

                liveView.appendChild(highlighter);
                liveView.appendChild(p);


                children.push(highlighter);
                children.push(p);
            }
        }


        window.requestAnimationFrame(predictWebcam);
    });
}
}