import * as go from 'gojs';

let myDiagram: go.Diagram;
let defaultNode: go.Node;
let portColor = "#6cafdb";
let portMenu: go.Adornment;
let nodeMenu: go.Adornment;
const $ = go.GraphObject.make; //for conciseness in defining node templates

export default function init() {

    myDiagram =
        new go.Diagram("myDiagramDiv",  //Diagram refers to its DIV HTML element by id
            {
                "undoManager.isEnabled": true,
                "linkingTool.direction": go.LinkingDirection.ForwardsOnly
            });
    //Init Listeners
    initializeManagers();

    initializeContextMenu();
    initializeNodeMenu();
    initializeNodeTemplates();

    myDiagram.toolManager.clickCreatingTool.archetypeNodeData = {
        category: "Question",
        name: "Nieuwe Vraag",
        type: "SingleChoice",
        bottomArray: []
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
        // don't bother with binding GraphObject.visible if there's no predicate
        visiblePredicate ? new go.Binding("visible", "", (o, e) => o.diagram ? visiblePredicate(o, e) : false).ofObject() : {});
}

function initializeManagers() {
    myDiagram.addDiagramListener("Modified", e => {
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
    // This is just a mock function, replace it with your actual data fetching logic
    return Promise.resolve([
        {id: "SingleChoice", name: "Single Choice"},
        {id: "MultipleChoice", name: "Multiple Choice"},
        {id: "Range", name: "Range"},
        {id: "Open", name: "Open"},
        // Add more question types here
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

    //region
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
    //endregion

    const headerDiv = document.createElement('div');
    headerDiv.className = "col-md-12";

    const cat = document.createElement('h2');
    cat.textContent = node != null ? node.data.category + " :" : "No category found :";
    cat.className = "col col-md-6";

    const dropdownTypeSelection = document.createElement('div');
    const typeSelectionButton = document.createElement('a');

    if (node != null && node.data.category == "Question") {
        dropdownTypeSelection.className = "dropdown align-items-right col col-md-6";

        //region
        typeSelectionButton.className = "btn btn-secondary dropdown-toggle mb-2";
        typeSelectionButton.id = "dropdownMenuButton";
        typeSelectionButton.setAttribute("data-bs-toggle", "dropdown");
        typeSelectionButton.setAttribute("aria-haspopup", "true");
        typeSelectionButton.setAttribute("aria-expanded", "false");
        typeSelectionButton.type = "button";
        typeSelectionButton.textContent = "Selecteer Vraagtype";
        typeSelectionButton.oninput = function () {
            node.data.type = typeSelectionButton.textContent;
            node.updateTargetBindings();
        };
        //endregion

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
        item.onclick = function () {
            typeSelectionButton.textContent = shownValue;
            if (node != null) {
                node.data.type = type;
            }
        }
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
                            delButton.onclick = function () {
                                answers.removeChild(answerdiv)
                            };
                            delButton.innerHTML = '<i class="bi bi-trash3"></i>';

                            wrapperDiv.appendChild(delButton);

                            answerdiv.appendChild(wrapperDiv);

                            answerdiv.appendChild(document.createElement('br'));
                            answers.appendChild(answerdiv);
                            i++;
                        }
                        break;
                    case "Range":
                        answerPorts.sort((a: any, b: any) => a.portText - b.portText);
                        for (const answer of answerPorts) {
                            const answerdiv = document.createElement('div');
                            answerdiv.className = "col col-md-12";
                            answerdiv.id = "answer" + i;
                            answerdiv.appendChild(createAnswerLabel("Range " + i + ": "));
                            answerdiv.appendChild(createAnswerField(answer));
                            answers.appendChild(answerdiv);
                            i++;
                        }
                        break;
                    default:
                        //Open Question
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
        addAnswerButton.onclick = function () {
            const answerdiv = document.createElement('div');
            answerdiv.className = "col col-md-12";
            answerdiv.id = "answer" + i;

            const wrapperDiv = document.createElement('div');
            wrapperDiv.style.display = 'flex';
            wrapperDiv.style.justifyContent = 'space-between';

            wrapperDiv.appendChild(createAnswerLabel("Answer " + i + ": "));
            wrapperDiv.appendChild(createAnswerField({portText: "New Answer", portId: (node?.data.key + "-" + i)}));

            const delButton = document.createElement('button');
            delButton.className = "btn btn-danger ms-2";
            delButton.id = "deleteAnswerButton";
            delButton.onclick = function () {
                answers.removeChild(answerdiv)
            };
            delButton.innerHTML = '<i class="bi bi-trash3"></i>';

            wrapperDiv.appendChild(delButton);

            answerdiv.appendChild(wrapperDiv);

            answerdiv.appendChild(document.createElement('br'));
            answers.appendChild(answerdiv);
        }
        popup.appendChild(addAnswerButton);
        myDiagram.isModified = true;
    }

    function createAnswerLabel(txt: string) {
        const answerLabel = document.createElement('label');
        answerLabel.className = "row form-label mx-4 mt-2";
        answerLabel.textContent = txt;
        return answerLabel;
    }

    function createAnswerField(answer: any) {

        const answerElement = document.createElement('input');
        answerElement.type = 'text';
        answerElement.value = answer.portText.length > 0 ? answer.portText : "No answer found";
        answerElement.className = "row col col-mb-12 mx-4";
        answerElement.id = answer.portId;

        return answerElement;
    }

    function findInputElement(e: Element | null) {
        console.log(e);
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
    saveButton.onclick = function () {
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
                //TODO: REMOVE
                console.log(answerTexts);
                //--------------------------------
                //node.data.bottomArray = [];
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
    }
    popup.appendChild(saveButton);

    const closeButton = document.createElement('button');
    closeButton.textContent = 'Close';
    closeButton.className = 'btn btn-danger justify-content-center col col-md-3 m-4';
    closeButton.onclick = function () {
        document.body.removeChild(popup);
    };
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
        // Node Body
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
                }, new go.Binding("text", "name").makeTwoWay()))), // end Auto Panel body

        // Bottom ports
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
        $(go.Link,  // TODO: Revert toCustomLink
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
                (e, obj) =>
                    e.diagram.commandHandler.pasteSelection(e.diagram.toolManager.contextMenuTool.mouseDownPoint),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canPasteSelection(o.diagram.toolManager.contextMenuTool.mouseDownPoint);
                        return true;
                    } else return false;
                }),

            makeButton("Undo",
                (e, obj) => e.diagram.commandHandler.undo(),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canUndo();
                        return true;
                    } else return false;
                }),
            makeButton("Redo",
                (e, obj) => e.diagram.commandHandler.redo(),
                o => {
                    if (o.diagram) {
                        o.diagram.commandHandler.canRedo();
                        return true;
                    } else return false;
                }),
            makeButton("Nieuwe Informatie", (e) => {
                myDiagram.model.addNodeData({
                    category: "Information",
                    name: "Nieuwe Informatie",
                    bottomArray: [],
                    loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
                })
            }),
            makeButton("Nieuwe Titel", (e) => {
                myDiagram.model.addNodeData({
                    category: "Title",
                    name: "Nieuwe Titel",
                    bottomArray: [],
                    loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
                })
            }),
            makeButton("Nieuwe Vraag", (e) => {
                    myDiagram.model.addNodeData({
                        category: "Question",
                        name: "Nieuwe Vraag",
                        type: "SingleChoice",
                        bottomArray: [],
                        loc: ""+ myDiagram.transformViewToDoc(e.viewPoint).x + " " + myDiagram.transformViewToDoc(e.viewPoint).x
                    })
                }
            )
        );
}

function initializeNodeMenu() {
    nodeMenu =  // context menu for each Node
        $("ContextMenu",
            makeButton("Copy", (e, obj) => e.diagram.commandHandler.copySelection()),
            makeButton("Delete",
                (e, obj) => e.diagram.commandHandler.deleteSelection()),
            $(go.Shape, "LineH", {strokeWidth: 2, height: 1, stretch: go.GraphObject.Horizontal})
        );
}

class CustomLink extends go.Link {
    constructor() {
        super();
    }

    findSidePortIndexAndCount(node: go.Node, port: go.Panel) {
        const nodedata = node.data;
        const portdata = port.data;
        let side;
        if ('_side' in port) {
            side = port._side;
        }
        const arr = nodedata[side + "Array"];
        const len = arr.length;
        if (nodedata !== null) {
            for (let i = 0; i < len; i++) {
                if (arr[i] === portdata) return [i, len];
            }
        }
        return [-1, len];
    }


    computeEndSegmentLength(node: go.Node, port: go.Panel, spot: go.Spot, from: boolean) {
        const esl = super.computeEndSegmentLength(node, port, spot, from);
        const other = this.getOtherPort(port);
        if (port !== null && other !== null) {
            const thispt = port.getDocumentPoint(this.computeSpot(from));
            const otherpt = other.getDocumentPoint(this.computeSpot(!from));
            if (Math.abs(thispt.x - otherpt.x) > 20 || Math.abs(thispt.y - otherpt.y) > 20) {
                const info = this.findSidePortIndexAndCount(node, port);
                const idx = info[0];
                const count = info[1];
                if ('_side' in port) {
                    if (port._side == "top" || port._side == "bottom") {
                        if (otherpt.x < thispt.x) {
                            return esl + 4 + idx * 8;
                        } else {
                            return esl + (count - idx - 1) * 8;
                        }
                    } else {  // left or right
                        if (otherpt.y < thispt.y) {
                            return esl + 4 + idx * 8;
                        } else {
                            return esl + (count - idx - 1) * 8;
                        }
                    }
                }
            }
        }
        return esl;
    }

    hasCurviness() {
        if (isNaN(this.curviness)) return true;
        return super.hasCurviness();
    }

    computeCurviness() {
        if (isNaN(this.curviness)) {
            const fromnode = this.fromNode;
            const fromport = this.fromPort;
            const fromspot = this.computeSpot(true);
            const frompt = fromport?.getDocumentPoint(fromspot);
            const tonode = this.toNode;
            const toport = this.toPort;
            const tospot = this.computeSpot(false);
            const topt = toport?.getDocumentPoint(tospot);
            if (frompt && topt && fromnode && tonode && fromport instanceof go.Panel && toport instanceof go.Panel) {
                if (Math.abs(frompt.x - topt.x) > 20 || Math.abs(frompt.y - topt.y) > 20) {
                    if ((fromspot.equals(go.Spot.Left) || fromspot.equals(go.Spot.Right)) &&
                        (tospot.equals(go.Spot.Left) || tospot.equals(go.Spot.Right))) {
                        const fromseglen = this.computeEndSegmentLength(fromnode, fromport, fromspot, true);
                        const toseglen = this.computeEndSegmentLength(tonode, toport, tospot, false);
                        const c = (fromseglen - toseglen) / 2;
                        if (frompt.x + fromseglen >= topt.x - toseglen) {
                            if (frompt.y < topt.y) return c;
                            if (frompt.y > topt.y) return -c;
                        }
                    } else if ((fromspot.equals(go.Spot.Top) || fromspot.equals(go.Spot.Bottom)) &&
                        (tospot.equals(go.Spot.Top) || tospot.equals(go.Spot.Bottom))) {
                        const fromseglen = this.computeEndSegmentLength(fromnode, fromport, fromspot, true);
                        const toseglen = this.computeEndSegmentLength(tonode, toport, tospot, false);
                        const c = (fromseglen - toseglen) / 2;
                        if (frompt.x + fromseglen >= topt.x - toseglen) {
                            if (frompt.y < topt.y) return c;
                            if (frompt.y > topt.y) return -c;
                        }
                    }
                }
            }
        }
        return super.computeCurviness();
    }

}

function addPort(side: string) {
    myDiagram.startTransaction("addPort");
    myDiagram.selection.each(node => {
        // skip any selected Links
        if (!(node instanceof go.Node)) return;
        // compute the next available index number for the side
        let i = 0;
        while (node.findPort(side + i.toString()) !== node) i++;
        // now this new port name is unique within the whole Node because of the side prefix
        const name = side + i.toString();
        // get the Array of port data to be modified
        const arr = node.data[side + "Array"];
        if (arr) {
            // create a new port data object
            const newportdata = {
                portId: name,
                portColor: getPortColor()
            };
            // and add it to the Array of port data
            myDiagram.model.insertArrayItem(arr, -1, newportdata);
        }
    });
    myDiagram.commitTransaction("addPort");
}

function removePort(port: go.Part) {
    myDiagram.startTransaction("removePort");
    const pid = port.portId;
    if (port.panel) {
        let arr = port.panel.itemArray;
        if (arr != null && arr.length >= 2 && port.part != null) {
            for (let i = 0; i < arr.length; i++) {
                if (arr[i].portId === pid) {
                    myDiagram.model.removeArrayItem(arr, i);
                    break;
                }
            }
        }
        myDiagram.commitTransaction("removePort");
    }
}

function getPortColor() {
    return portColor;
}

function save() {
    let savedModel = document.getElementById("mySavedModel") as HTMLInputElement;
    savedModel.value = myDiagram.model.toJson();
    myDiagram.isModified = false;
    console.log('Saved model:', myDiagram.model.toJson()); // This line will print the saved model to the console
    return myDiagram.model.toJson();
}

function load() {
    let savedModel = document.getElementById("mySavedModel") as HTMLInputElement;
    myDiagram.model = go.Model.fromJson(savedModel.value);
}

document.querySelector('form')?.addEventListener('submit', function (event: Event) {
    event.preventDefault(); // Prevent the form from submitting normally
    const form: HTMLFormElement = document.querySelector('form') as HTMLFormElement;
    save();
    form.submit()
});

window.addEventListener('DOMContentLoaded', init);