import * as signalR from "@microsoft/signalr";


function showNoteText(selectElement: HTMLSelectElement): void {
    const selectedOption = selectElement.options[selectElement.selectedIndex];
    const noteTextArea = document.getElementById('noteTextArea') as HTMLTextAreaElement;

    // Find the index of the last occurrence of ' ('
    const delimiterIndex = selectedOption.text.lastIndexOf(' (');

    // Extract the text before the delimiter index
    noteTextArea.value = selectedOption.text.slice(0, delimiterIndex).trim();
}

document.addEventListener('DOMContentLoaded', (event) => {
    const selectElement = document.getElementById('noteDropdown') as HTMLSelectElement;
    if (selectElement) {
        selectElement.onchange = () => showNoteText(selectElement);
        showNoteText(selectElement);
    }
});

window.onload = function (): void {
    if (window.location.pathname.includes('GuideSelect')) {
        const flowDropdown = document.getElementById('flowDropdown') as HTMLSelectElement;
        const startFlowForm = document.getElementById('startFlowForm') as HTMLFormElement;
        const editNoteForm = document.getElementById('editNoteForm') as HTMLFormElement;

        if (flowDropdown) {
            flowDropdown.addEventListener('change', () => setFlowId(flowDropdown.value));
        }

        if (startFlowForm) {
            startFlowForm.addEventListener('submit', (event) => joinGroupAndSubmit(event, 'startFlowForm'));
        }

        // if (editNoteForm) {
        //     editNoteForm.addEventListener('submit', (event) => joinGroupAndSubmit(event, 'editNoteForm'));
        // }

        if (flowDropdown && flowDropdown.options.length > 0) {
            setFlowId(flowDropdown.options[flowDropdown.selectedIndex].value);
        }
    }
    if (window.location.pathname.includes('GuideNotes') || window.location.pathname.includes('GuideEditNotes')) {
        const select = document.getElementsByClassName('longDropdown')[0] as HTMLSelectElement;
        for (let i = 0; i < select.options.length; i++) {
            const option = select.options[i];
            if (option.text.length > 50) {
                option.text = option.text.substring(0, 50) + '...';
            }
        }
    }
}

function setFlowId(value: string) {
    const startFlowFormFlowId = document.getElementById('startFlowFormFlowId') as HTMLInputElement;
    const editNoteFormFlowId = document.getElementById('editNoteFormFlowId') as HTMLInputElement;

    if (startFlowFormFlowId) {
        startFlowFormFlowId.value = value;
    }

    if (editNoteFormFlowId) {
        editNoteFormFlowId.value = value;
    }
}

function joinGroupAndSubmit(event: Event, formId: string) {
    event.preventDefault();

    const form = document.getElementById(formId) as HTMLFormElement;
    const flowId = (document.getElementById(formId + 'FlowId') as HTMLInputElement).value; // startFlowForm
    const guideName = (document.getElementById('guideName') as HTMLInputElement).value;
    const groupName = `${flowId}_${guideName}`;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/flowHub")
        .build();

    connection.start().then(() => {
        connection.invoke("JoinGroup", groupName).then(() => {
            form.submit();
        }).catch(err => {
            console.error(err.toString());
        });
        connection.invoke("SendFlowSelection", groupName)
            .catch(err => {
                console.error("Error sending flow selection:", err);
            });
    }).catch(err => {
        console.error(err.toString());
    });
}