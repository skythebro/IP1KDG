import * as signalR from "@microsoft/signalr";

const connection: signalR.HubConnection = new signalR.HubConnectionBuilder()
    .withUrl("/flowHub")
    .build();

// Create the modal dialog
let modal: HTMLDivElement = document.createElement('div');
modal.style.display = 'none';
modal.style.position = 'fixed';
modal.style.zIndex = '1';
modal.style.left = '0';
modal.style.top = '0';
modal.style.width = '100%';
modal.style.height = '100%';
modal.style.overflow = 'auto';
modal.style.backgroundColor = 'rgba(0,0,0,0.4)';

// Create the modal content
let modalContent: HTMLDivElement = document.createElement('div');
modalContent.style.backgroundColor = '#fefefe';
modalContent.style.margin = '15% auto';
modalContent.style.padding = '20px';
modalContent.style.border = '1px solid #888';
modalContent.style.width = '50%';
modalContent.className = 'border border-4 border-dark rounded-pill text-center fs-2 fw-bolder';
modalContent.id = 'modalContent';
modalContent.innerHTML = 'De begeleider heeft de vragenlijst gepauzeerd. Wacht even tot de begeleider de vragenlijst weer hervat.';


// Add the modal content to the modal
modal.appendChild(modalContent);

// Add the modal to the body
document.body.appendChild(modal);

connection.on("ReceiveFlowStatus", async (flowId: string, status: string) => {
    switch (status) {
        case "Active":
            // todo: remove window.location.pathname === '/' as this will prob not be the main page
            if (window.location.pathname === '/UserFlow/StartFlowGuide' || window.location.pathname === '/') {
                await new Promise(resolve => setTimeout(resolve, 500));
                window.location.href = `/UserFlow/Index?flowId=${flowId}`;
            }
            modalContent.classList.remove('pause-modal-content');
            modal.style.display = 'none';
            break;
        case "Inactive":
            if (window.location.pathname.includes(`/UserFlow/FlowNodeView`) || window.location.pathname.includes(`/UserFlow/Index`) || window.location.pathname.includes(`/UserFlow/EndPage`)) {
                await new Promise(resolve => setTimeout(resolve, 500));
                window.location.href = `/UserFlow/StartFlowGuide`;
            }
            break;
        case "Paused":
            if (window.location.pathname.includes(`/UserFlow/FlowNodeView`)) {
                modalContent.classList.add('pause-modal-content');
                modal.style.display = 'block';
            }
            break;
        default:
            // Hide the modal for any other status
            modalContent.classList.remove('pause-modal-content');
            modal.style.display = 'none';
            break;
    }
});


connection.on("ReceiveAnswer", function (answer: string) {
    if (window.location.pathname === '/UserFlow/FlowNodeView') {
        let openQuestionAnswers: HTMLInputElement = document.getElementById("openQuestionAnswers") as HTMLInputElement;
        openQuestionAnswers.value += answer + ";o7;";
    }
});

connection.on("EndQuestion", function () {
    if (window.location.pathname.includes('/UserFlow/UserOpenQuestion')) {
        let form: HTMLFormElement = document.querySelector("form") as HTMLFormElement;
        form.style.display = 'none';
        let submitMessage: HTMLParagraphElement = document.getElementById('submitMessage') as HTMLParagraphElement;
        submitMessage.style.display = 'block';
        submitMessage.innerText = 'Er is op dit moment geen open vraag actief gelieve terug naar het scherm te kijken';
        sessionStorage.removeItem('formSubmitted');
    }
});

connection.on("StartQuestion", function () {
    if (window.location.pathname === '/UserFlow/UserOpenQuestion') {
        let textElement: HTMLTextAreaElement = document.getElementById('userAnswer') as HTMLTextAreaElement;
        textElement.value = "";
        textElement.disabled = false;
        let form: HTMLFormElement = document.querySelector("form") as HTMLFormElement;
        form.style.display = 'block';
        let submitMessage: HTMLParagraphElement = document.getElementById('submitMessage') as HTMLParagraphElement;
        submitMessage.style.display = 'none';
        submitMessage.innerText = 'Bedankt voor je antwoord! Wacht nu even tot iedereen heeft geantwoord.';
    }
});

let groupNameGlobal: string = '';

connection.on("ReceiveFlowSelection", (groupName: string) => {
    if (window.location.pathname === '/UserFlow/StartFlowGuide' || window.location.pathname === '/') {
        groupNameGlobal = groupName;
    }
});

if (window.location.pathname.includes('/UserFlow/UserOpenQuestion') || window.location.pathname.includes('StartFlowGuide')) {
    connection.start().then(function () {
        setInterval(() => {
            connection.send("Ping");
        }, 5000);
        const groupName: HTMLInputElement = document.getElementById('groupName') as HTMLInputElement
        connection.invoke("JoinGroup", groupName.value).catch(function (err) {
            return console.error(err.toString());
        });
    }).catch(function (err) {
        return console.error(err.toString());
    });
} else if (groupNameGlobal !== '' && (window.location.pathname.includes('/UserFlow/StartFlowGuide') || window.location.pathname === '/')) {
    connection.start().then(function () {
        setInterval(() => {
            connection.send("Ping");
        }, 5000);
        connection.invoke("JoinGroup", groupNameGlobal).catch(function (err) {
            return console.error(err.toString());
        });
    }).catch(function (err) {
        return console.error(err.toString());
    });
} else if (window.location.pathname.includes('GuideSelect')) {
    connection.start().then(function() {
        setInterval(() => {
            connection.send("Ping");
        }, 5000);
    }).catch(function (err) {
        return console.error(err.toString());
    });
} else {
    connection.start().then(function() {
        setInterval(() => {
            connection.send("Ping");
        }, 5000);
    }).catch(function (err) {
        return console.error(err.toString());
    });
    if (window.location.pathname.includes('/UserFlow/StartFlowGuide') || window.location.pathname === '/') {
        setTimeout(() => {
            window.location.reload();
        }, 5000);
    }
}
