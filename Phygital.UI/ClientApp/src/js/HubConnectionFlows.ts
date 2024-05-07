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
modalContent.style.width = '80%';

// Add the modal content to the modal
modal.appendChild(modalContent);

// Add the modal to the body
document.body.appendChild(modal);

connection.on("ReceiveFlowStatus", async (flowId: string, status: string) => {
    switch (status) {
        case "Active":
            if (window.location.pathname === '/UserFlow/StartFlowGuide' || window.location.pathname === '/') {
                await new Promise(resolve => setTimeout(resolve, 1000)); // Wait for 1 second
                window.location.href = `/UserFlow/Index?flowId=${flowId}`;
            }
            modal.style.display = 'none';
            break;
        case "Inactive":
            if (window.location.pathname.includes(`/UserFlow/FlowNodeView`)) {
                await new Promise(resolve => setTimeout(resolve, 1000)); // Wait for 1 second
                window.location.href = `/UserFlow/StartFlowGuide`;
            }
            break;
        case "Paused":
            if (window.location.pathname === `/UserFlow/FlowNodeView`) {
                modalContent.textContent = 'The guide has paused the questionnaire. Please wait for the guide to resume the questionnaire.';
                modal.style.display = 'block';
            }
            break;
        default:
            // Hide the modal for any other status
            modal.style.display = 'none';
            break;
    }
});

connection.start();