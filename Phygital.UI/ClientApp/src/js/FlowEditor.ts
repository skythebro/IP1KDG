import * as go from 'gojs';

let myDiagram: go.Diagram;
let defaultNode: go.Node;
let portColor = "#6cafdb";
let nodeMenu: go.Adornment;
const $ = go.GraphObject.make; 
let newNodeCounter = 0;

export default function init() {

    myDiagram =
        new go.Diagram("myDiagramDiv",  
            {
                "undoManager.isEnabled": true,
                "linkingTool.direction": go.LinkingDirection.ForwardsOnly
            });

    initializeManagers();

    initializeContextMenu();
    initializeNodeMenu();
    initializeNodeTemplates();

    myDiagram.toolManager.clickCreatingTool.archetypeNodeData = {
        key:  "-"+ newNodeCounter++,
        category: "Question",
        name: "Nieuwe Vraag",
        type: "SingleChoice",
        bottomArray: [ {portColor: portColor, portId: "-"+ newNodeCounter++ +"-1", portText: "Antwoord 1"}],
    };

    load();

    document.getElementById("SaveButton")?.addEventListener("click", save);
    document.getElementById("LoadButton")?.addEventListener("click", load);
}

function makeButton(text: string,
                    action: (e: go.InputEvent, obj: go.GraphObject) => void,
                    visiblePredicate?: (o: go.GraphObject, e: go.InputEvent) => boolean) {
    return $("ContextMenuButton",
        $(go.TextBlock, text),
        {click: action},

        visiblePredicate ? new go.Binding("visible", "", (o, e) => o.diagram ? visiblePredicate(o, e) : false).ofObject() : {});
}

function initializeManagers() {
    myDiagram.addDiagramListener("Modified", _ => {
        const button = document.getElementById("SaveButton") as HTMLButtonElement
        button.disabled = !myDiagram.isModified;
        const idx = document.title.indexOf("*");
        if (myDiagram.isModified) {
            if (idx < 0) document.title += "*";
        } else {
            if (idx >= 0) document.title = document.title.slice(0, idx);
        }
    });
}

function fetchQuestionTypes(): Promise<Array<{ id: string, name: string }>> {

    return Promise.resolve([
        {id: "SingleChoice", name: "Single Choice"},
        {id: "MultipleChoice", name: "Multiple Choice"},
        {id: "Range", name: "Range"},
        {id: "Open", name: "Open"},

    ]);
}

function showNodeInfo(tempNode: go.GraphObject) {
    let node: go.Node | null;
    if (tempNode.part != null) {
        node = myDiagram.findNodeForKey(tempNode.part.key);
    } else {
        return;
    }
    const popup = document.createElement('div');


    popup.id = 'popup';
    popup.style.position = 'fixed';
    popup.style.top = '50%';
    popup.style.left = '50%';
    popup.style.transform = 'translate(-50%,-50%)';
    popup.style.x = '50%';
    popup.style.y = '50%';
    popup.style.width = '50%';
    popup.style.maxHeight = '50%';
    popup.style.overflow = 'auto';
    popup.style.backgroundColor = '#FFF';
    popup.style.border = '1px solid #000';
    popup.style.borderRadius = '5px';
    popup.style.margin = '10px';
    popup.style.padding = '10px';
    popup.style.zIndex = '1000';


    const headerDiv = document.createElement('div');
    headerDiv.className = "col-md-12";

    const cat = document.createElement('h2');
    cat.textContent = node != null ? node.data.category + " :" : "No category found :";
    cat.className = "col col-md-6";

    const dropdownTypeSelection = document.createElement('div');
    const typeSelectionButton = document.createElement('a');

    if (node != null && node.data.category == "Question") {
        dropdownTypeSelection.className = "dropdown align-items-right col col-md-6";
        
        typeSelectionButton.className = "btn btn-secondary dropdown-toggle mb-2";
        typeSelectionButton.id = "dropdownMenuButton";
        typeSelectionButton.setAttribute("data-bs-toggle", "dropdown");
        typeSelectionButton.setAttribute("aria-haspopup", "true");
        typeSelectionButton.setAttribute("aria-expanded", "false");
        typeSelectionButton.type = "button";
        typeSelectionButton.textContent = "Selecteer Vraagtype";
        typeSelectionButton.addEventListener('input', function () {
            node.data.type = typeSelectionButton.textContent;
            node.updateTargetBindings();
        });

        dropdownTypeSelection.appendChild(typeSelectionButton);

        const typeSelection = document.createElement('ul')
        typeSelection.className = "dropdown-menu";
        fetchQuestionTypes().then(questionTypes => {
            questionTypes.forEach(questionType => {
                typeSelection.appendChild(dropdownItem(questionType.id, questionType.name));
            });
        });
        dropdownTypeSelection.appendChild(typeSelection);

        typeSelectionButton.textContent = node.data.type;
    }

    function dropdownItem(type: string, shownValue: string) {
        const listItem = document.createElement('li');
        const item = document.createElement('a');
        item.className = "dropdown-item";
        item.textContent = shownValue;
        item.id = type;
        item.href = "#";
        item.addEventListener('click', function () {
            typeSelectionButton.textContent = shownValue;
            if (node != null) {
                node.data.type = type;
                
            }
        });
        listItem.appendChild(item);
        return listItem;
    }

    const text = document.createElement('input');
    text.type = 'text';
    text.value = node != null ? node.data.name : "No node found";
    text.className = "col col-md-12";
    text.style.marginBottom = "10px";
    text.id = "nodeText";

    headerDiv.appendChild(cat);
    headerDiv.appendChild(dropdownTypeSelection);
    headerDiv.appendChild(text);

    popup.appendChild(headerDiv);

    const answers = document.createElement('div');

    if (node?.data.category === "Question") {
        answers.id = "answers";
        const answerPorts = node ? node.data.bottomArray : [];
        let i = 1;
        if (node == null) return;
        switch (node.data.category) {
            case "Question":
                switch (node.data.type) {
                    case "SingleChoice":
                    case "MultipleChoice":
                        for (const answer of answerPorts) {
                            const answerdiv = document.createElement('div');
                            answerdiv.className = "col col-md-12";
                            answerdiv.id = "answer" + i;

                            const wrapperDiv = document.createElement('div');
                            wrapperDiv.style.display = 'flex';
                            wrapperDiv.style.justifyContent = 'space-between';

                            wrapperDiv.appendChild(createAnswerLabel("Answer " + i + ": "));
                            wrapperDiv.appendChild(createAnswerField(answer));

                            const delButton = document.createElement('button');
                            delButton.className = "btn btn-danger ms-2";
                            delButton.id = "deleteAnswerButton";
                            delButton.addEventListener('click', function () {
                                answers.removeChild(answerdiv)

                            });
                            delButton.innerHTML = '<i class="bi bi-trash3"></i>';

                            wrapperDiv.appendChild(delButton);

                            answerdiv.appendChild(wrapperDiv);

                            answerdiv.appendChild(document.createElement('br'));
                            answers.appendChild(answerdiv);
                            i += 1;
                        }
                        break;
                    case "Range":
                        answerPorts.sort((a: any, b: any) => a.portText - b.portText);
                        for (const answer of answerPorts) {
                            const answerdiv = document.createElement('div');
                            answerdiv.className = "col col-md-12";
                            answerdiv.id = "answer" + i;

                            const wrapperDiv = document.createElement('div');
                            wrapperDiv.style.display = 'flex';
                            wrapperDiv.style.justifyContent = 'space-between';

                            wrapperDiv.appendChild(createAnswerLabel("Option " + i + ": "));
                            wrapperDiv.appendChild(createAnswerField(answer));

                            const delButton = document.createElement('button');
                            delButton.className = "btn btn-danger ms-2";
                            delButton.id = "deleteAnswerButton";
                            delButton.addEventListener('click', function () {
                                answers.removeChild(answerdiv)
                            });
                            delButton.innerHTML = '<i class="bi bi-trash3"></i>';

                            wrapperDiv.appendChild(delButton);

                            answerdiv.appendChild(wrapperDiv);

                            answerdiv.appendChild(document.createElement('br'));
                            answers.appendChild(answerdiv);
                            i += 1;
                        }
                        break;
                    default:

                        answers.appendChild(createAnswerLabel("Open Answer:"));
                        const af = createAnswerField({portText: "Open Question", portId: answerPorts[0]});
                        af.disabled = true;
                        answers.appendChild(af);
                        break;
                }
                break;
        }
        popup.appendChild(answers);

        const addAnswerButton = document.createElement('button');
        addAnswerButton.textContent = 'Add Answer';
        addAnswerButton.className = 'btn btn-primary justify-content-center col col-md-3 m-4';
        addAnswerButton.addEventListener('click', function () {
            const answerdiv = document.createElement('div');
            answerdiv.className = "col col-md-12";
            answerdiv.id = "answer" + i;

            const wrapperDiv = document.createElement('div');
            wrapperDiv.style.display = 'flex';
            wrapperDiv.style.justifyContent = 'space-between';

            wrapperDiv.appendChild(createAnswerLabel("Option " + i + ": "));
            wrapperDiv.appendChild(createAnswerField(null,i));

            const delButton = document.createElement('button');
            delButton.className = "btn btn-danger ms-2";
            delButton.id = "deleteAnswerButton";
            delButton.addEventListener('click', function () {
                answers.removeChild(answerdiv)
            });
            delButton.innerHTML = '<i class="bi bi-trash3"></i>';

            wrapperDiv.appendChild(delButton);

            answerdiv.appendChild(wrapperDiv);

            answerdiv.appendChild(document.createElement('br'));
            answers.appendChild(answerdiv);
            i += 1;
        });
        popup.appendChild(addAnswerButton);
        myDiagram.isModified = true;
    }

    function createAnswerLabel(txt: string) {
        const answerLabel = document.createElement('label');
        answerLabel.className = "row form-label mx-4 mt-2";
        answerLabel.textContent = txt;
        return answerLabel;
    }

    function createAnswerField(answer?: any, i?: number) {

        const answerElement = document.createElement('input');
        answerElement.type = 'text';
        answerElement.className = "row col col-mb-12 mx-4";
        if(answer != null) {
            answerElement.value = answer.portText.length > 0 ? answer.portText : "No answer found";
            answerElement.id = answer.portId;
        }else{
            answerElement.value = "";
            answerElement.id = node?.key + "-" + i;
        }
        return answerElement;
    }

    function findInputElement(e: Element | null) {
        if (e != null) {
            let children = e.children;
            for (let i = 0; i < children.length; i++) {
                let item = children.item(i)
                if (item instanceof HTMLInputElement) {
                    return item;
                } else if (item instanceof HTMLDivElement) {
                    return findInputElement(item);
                }
            }
        }
    }

    const saveButton = document.createElement('button');
    saveButton.textContent = 'Save';
    saveButton.className = 'btn btn-success justify-content-center col col-md-3 m-4';
    saveButton.addEventListener('click', function () {
        if (node != null) {
            node.data.name = text.value;
            let answerTexts: HTMLInputElement[] = [];
            if (node.data.bottomArray.length > 0) {
                for (let i = 0; i < answers.children.length; i++) {
                    let e = findInputElement(answers.children.item(i))
                    if (e != null) {
                        answerTexts.push(e);
                    }
                }
                let standardPortColor = node.data.bottomArray[0].portColor;
                node.data.bottomArray = [];
                for (let j = 0; j < answerTexts.length; j++) {
                    node.data.bottomArray.push({
                            portColor: standardPortColor,
                            portId: answerTexts[j].id,
                            portText: answerTexts[j].value
                        }
                    )
                }
            }
            node.updateTargetBindings();
            myDiagram.links.filter(l => l.fromNode === node).each(l => l.updateRelationshipsFromData());
        }
        myDiagram.isModified = true;
        document.body.removeChild(popup);
        const saveButton = document.getElementById("SaveButton") as HTMLButtonElement;
        if (saveButton) {
            saveButton.disabled = !myDiagram.isModified;
        }
    });
    popup.appendChild(saveButton);

    const closeButton = document.createElement('button');
    closeButton.textContent = 'Close';
    closeButton.className = 'btn btn-danger justify-content-center col col-md-3 m-4';
    closeButton.addEventListener('click', function () {
        document.body.removeChild(popup);
    });

    popup.appendChild(closeButton);

    document.body.prepend(popup);
}

function initializeNodeTemplates() {
    const portSize = new go.Size(8, 8);

    defaultNode = $(go.Node, "Table", {
            locationObjectName: "BODY",
            locationSpot: go.Spot.Center,
            toSpot: go.Spot.Top,
            toLinkable: true,
            fromLinkable: false,
            contextMenu: nodeMenu,
            doubleClick: function (e, node) {
                if (document.getElementById("popup") == null) {
                    showNodeInfo(node);
                }
            }
        },
        new go.Binding("location", "loc", go.Point.parse).makeTwoWay(go.Point.stringify),
        $(go.Panel, "Auto", {
                row: 1,
                column: 1,
                name: "BODY",
                stretch: go.Stretch.Fill
            },
            $(go.Shape, "RoundedRectangle", {
                name: "SHAPE",
                fill: "#dbf6cb",
                stroke: "#d785fa",
                strokeWidth: 2,
                minSize: new go.Size(150, 80)
            }), $(go.Panel, "Vertical",
                $(go.TextBlock, {
                    name: "TITLEBLOCK",
                    margin: 10,
                    textAlign: "center",
                    font: "bolder 15px Segoe UI,sans-serif",
                    stroke: "#484848",
                    editable: false
                }, new go.Binding("text", "category").makeTwoWay()),
                $(go.TextBlock, {
                    name: "TEXTBLOCK",
                    margin: 10,
                    textAlign: "center",
                    wrap: go.Wrap.DesiredSize,
                    width: 130,
                    maxLines: 2,
                    font: "bold 13px Segoe UI,sans-serif",
                    stroke: "#484848",
                    editable: false
                }, new go.Binding("text", "name").makeTwoWay()))), 
        
        $(go.Panel, "Horizontal",
            new go.Binding("itemArray", "bottomArray"), {
                row: 2,
                column: 1,
                itemTemplate: $(go.Panel, {
                        _side: "bottom",
                        fromSpot: go.Spot.Bottom,
                        fromLinkable: true,
                        cursor: "pointer",
                        toLinkable: false,
                        fromMaxLinks: 1,
                        get toolTip(): go.Adornment | go.HTMLInfo | null {
                            return $("ToolTip", $(go.TextBlock, new go.Binding("text", "portText")));
                        }
                    },
                    new go.Binding("portId", "portId"),
                    $(go.Shape, "Rectangle", {
                            stroke: null,
                            strokeWidth: 0,
                            desiredSize: portSize,
                            margin: new go.Margin(0, 1)
                        },
                        new go.Binding("fill", "portColor"))
                )
            }
        )
    );
    myDiagram.nodeTemplate = defaultNode;

    myDiagram.linkTemplate =
        $(go.Link,  
            {
                routing: go.Routing.AvoidsNodes,
                corner: 4,
                curve: go.Curve.JumpGap,
                reshapable: true,
                relinkableTo: true
            },
            new go.Binding("points").makeTwoWay(),
            $(go.Shape, {stroke: "#2F4F4F", strokeWidth: 2}),
            $(go.Shape, {toArrow: "Standard", fill: "#2F4F4F", strokeWidth: 5, stroke: null})
        );
}

function initializeContextMenu() {
    myDiagram.contextMenu =
        $("ContextMenu",
            makeButton("Paste",
                (e, _) =>
                    e.diagram.commandHandler.pasteSelection(e.diagram.toolManager.contextMenuTool.mouseDownPoint),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canPasteSelection(o.diagram.toolManager.contextMenuTool.mouseDownPoint);
                        return true;
                    } else return false;
                }),

            makeButton("Undo",
                (e, _) => e.diagram.commandHandler.undo(),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canUndo();
                        return true;
                    } else return false;
                }),
            makeButton("Redo",
                (e, _) => e.diagram.commandHandler.redo(),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canRedo();
                        return true;
                    } else return false;
                }),
            makeButton("Nieuwe Informatie", (e) => {
                myDiagram.model.addNodeData({
                    key:  "-"+ newNodeCounter++,
                    category: "Information",
                    name: "Nieuwe Informatie",
                    bottomArray: [ {portColor: portColor, portId: "-"+ newNodeCounter++ +"-1", portText: "Antwoord 1"}],
                    loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
                })
            }),
            // makeButton("Nieuwe Titel", (e) => {
            //     myDiagram.model.addNodeData({
            //         key:  "-"+ newNodeCounter++,
            //         category: "Title",
            //         name: "Nieuwe Titel",
            //         bottomArray: [ {portColor: portColor, portId: "-"+ newNodeCounter++ +"-1", portText: "Antwoord 1"}],
            //         loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
            //     })
            // }),
            makeButton("Nieuwe Vraag", (e) => {
                    myDiagram.model.addNodeData({
                        key:  "-"+ newNodeCounter++,
                        category: "Question",
                        name: "Nieuwe Vraag",
                        type: "SingleChoice",
                        bottomArray: [ {portColor: portColor, portId: "-"+ newNodeCounter++ +"-1", portText: "Antwoord 1"}],
                        loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
                    })
                }
            )
        );
}

function initializeNodeMenu() {
    nodeMenu =  
        $("ContextMenu",
            makeButton("Copy", (e, _) => e.diagram.commandHandler.copySelection()),
            makeButton("Delete",
                (e, _) => e.diagram.commandHandler.deleteSelection()),
            $(go.Shape, "LineH", {strokeWidth: 2, height: 1, stretch: go.GraphObject.Horizontal})
        );
}

function getPortColor() {
    return portColor;
}

function save() {
    let savedModel = document.getElementById("mySavedModel") as HTMLInputElement;
    savedModel.value = myDiagram.model.toJson();
    myDiagram.isModified = false;
    return myDiagram.model.toJson();
}

function load() {
    let savedModel = document.getElementById("mySavedModel") as HTMLInputElement;
    myDiagram.model = go.Model.fromJson(savedModel.value);
}

document.querySelector('form')?.addEventListener('submit', function (event: Event) {
    event.preventDefault(); 
    const form: HTMLFormElement = document.querySelector('form') as HTMLFormElement;
    save();
    form.submit()
});

window.addEventListener('DOMContentLoaded', init);