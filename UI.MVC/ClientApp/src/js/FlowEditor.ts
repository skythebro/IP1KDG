import * as go from 'gojs';
import {Brush, Margin} from "gojs";

let myDiagram: go.Diagram;
let defaultNode: go.Node;
let questionNode: go.Node;
let titleNode: go.Node;
let informationNode: go.Node;
let portMenu: go.Adornment;
let nodeMenu: go.Adornment;
const $ = go.GraphObject.make; //for conciseness in defining node templates

export default function init() {

    myDiagram =
        new go.Diagram("myDiagramDiv",  //Diagram refers to its DIV HTML element by id
            {"undoManager.isEnabled": true});
    //Init Listeners
    initializeManagers();

    initializeContextMenu();
    initializeNodeMenu();
    initializePortMenu();
    initializeNodeTemplates();

    myDiagram.toolManager.clickCreatingTool.archetypeNodeData = {
        category: "Question",
        name: "New Node",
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

function showNodeInfo(tempNode: go.GraphObject) {
    let node;
    if (tempNode.part != null) {
        node = myDiagram.findNodeForKey(tempNode.part.key);
    } else {
        return;
    }
    const popup = document.createElement('div');
    
    //region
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
        
        dropdownTypeSelection.className = "dropdown show align-items-right col col-md-6";

        //region
        typeSelectionButton.className = "btn btn-secondary dropdown-toggle mb-2";
        typeSelectionButton.id = "dropdownMenuButton";
        typeSelectionButton.setAttribute("data-toggle", "dropdown");
        typeSelectionButton.setAttribute("aria-haspopup", "true");
        typeSelectionButton.setAttribute("aria-expanded", "false");
        typeSelectionButton.setAttribute("role", "button");
        typeSelectionButton.href = "#";
        typeSelectionButton.textContent = "Selecteer Vraagtype";
        //endregion
        
        dropdownTypeSelection.appendChild(typeSelectionButton);

        const typeSelection = document.createElement('div')
        typeSelection.className = "dropdown-menu";
        typeSelection.setAttribute("aria-labelledby", "dropdownMenuButton");

        typeSelection.appendChild(dropdownItem("SingleChoice", "Single Choice"));
        typeSelection.appendChild(dropdownItem("MultipleChoice", "Multiple Choice"));
        typeSelection.appendChild(dropdownItem("Range", "Range"));
        typeSelection.appendChild(dropdownItem("Open", "Open"));
        
        dropdownTypeSelection.appendChild(typeSelection);
    }
    function dropdownItem(type: string, shownValue: string) {
        const item = document.createElement('a');
        item.className = "dropdown-item";
        item.textContent = shownValue;
        item.id = type;
        item.href = "#";
        item.onclick = function () {
            typeSelectionButton.textContent = shownValue;
        }
        return item;
    }
    
    const text = document.createElement('input');
    text.type = 'text';
    text.value = node != null ? node.data.name : "No node found";
    text.className = "col col-md-12";

    headerDiv.appendChild(cat);
    headerDiv.appendChild(dropdownTypeSelection);
    headerDiv.appendChild(text);
    
    popup.appendChild(headerDiv);
    
    

    const answers = document.createElement('div');
    const answerPorts = node ? node.data.bottomArray : [];
    let i = 1;
    if (node == null) return;
    switch (node.data.category) {
        case "Question":
            switch (node.data.type){
                case "SingleChoice":
                    case "MultipleChoice":
                    for (const answer of answerPorts) {
                        answers.appendChild(createAnswerLabel("Answer " + i + ": "));
                        answers.appendChild(createAnswerField(answer));
                        i++;
                    }
                    break;  
                case "Range":
                    answerPorts.sort((a : any, b : any) => a.portText - b.portText);
                    for (const answer of answerPorts) {
                        answers.appendChild(createAnswerLabel("Range " + i + ": "));
                        answers.appendChild(createAnswerField(answer));
                        i++;
                    }
                    break;
                default:
                    //Open Question
                    answers.appendChild(createAnswerLabel("Open Answer:"));
                    const af= createAnswerField({portText: "Open Question", portId: answerPorts[0]});
                    af.disabled = true;
                    answers.appendChild(af);
                    break;
            }
            break;
            default:
                break;
    }
    popup.appendChild(answers);
    function createAnswerLabel(txt: string){
        const answerLabel = document.createElement('label');
        answerLabel.className = "row form-label mx-4 mt-2";
        answerLabel.textContent = txt;
        return answerLabel;
    }
    function createAnswerField(answer : any){
        
        const answerElement = document.createElement('input');
        answerElement.type = 'text';
        answerElement.value = answer.portText.length > 0 ? answer.portText : "No answer found";
        answerElement.className = "row col col-mb-12 mx-4";
        answerElement.id = answer.id;
        return answerElement;
    }

    const saveButton = document.createElement('button');
    saveButton.textContent = 'Save';
    saveButton.className = 'btn btn-success justify-content-center col col-md-3 m-4';
    saveButton.onclick = function () {
        if (node != null) {
            node.data.name = text.value;
            let answerTexts: HTMLInputElement[] = [];
            if (node.data.bottomArray.length > 0) {
                answers.childNodes.forEach((element) => {
                    if (element instanceof HTMLInputElement) {
                        answerTexts[answerTexts.length] = element;
                    }
                });
                let standardPortColor = node.data.bottomArray[0].portColor;
                for (let j = 0; j < answerTexts.length; j++) {
                        node.data.bottomArray[j] = {
                        portColor: standardPortColor,
                        //@ts-ignore
                        portId: answerTexts[j].id,
                        //@ts-ignore
                        portText: answerTexts[j].value
                    }
                }
            }
        }
        myDiagram.isModified = true;
        document.body.removeChild(popup);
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
            selectionObjectName: "BODY",
            contextMenu: nodeMenu,
            doubleClick: function (e, node) {
                showNodeInfo(node);
                //@ts-ignore   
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
                        contextMenu: portMenu,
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
                resegmentable: true,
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
                })/*,
            makeButton("New Question",
                (e) => 
                    myDiagram.toolManager.clickCreatingTool.archetypeNodeData = {
                        category: "Question",
                        name: "New Node",
                        bottomArray: []
                    })*/
        );
}

function initializePortMenu() {
    portMenu =  // context menu for each port
        $("ContextMenu",
            makeButton("Swap order",
                (e, obj) => {
                    if (obj.part) {
                        swapOrder(obj.part)
                    }
                }),
            makeButton("Remove port",
                // in the click event handler, the obj.part is the Adornment;
                // its adornedObject is the port
                (e, obj) => {
                    if (obj.part) {
                        removePort(obj.part)
                    }
                }),
            makeButton("Change color",
                (e, obj) => {
                    if (obj.part) {
                        changeColor(obj.part)
                    }
                }),
            makeButton("Remove side ports",
                (e, obj) => {
                    if (obj.part) {
                        removeAll(obj.part)
                    }
                })
        );
}

function initializeNodeMenu() {
    nodeMenu =  // context menu for each Node
        $("ContextMenu",
            makeButton("Copy", (e, obj) => e.diagram.commandHandler.copySelection()),
            makeButton("Delete",
                (e, obj) => e.diagram.commandHandler.deleteSelection()),
            $(go.Shape, "LineH", {strokeWidth: 2, height: 1, stretch: go.GraphObject.Horizontal}),
            makeButton("Add top port",
                (e, obj) => addPort("top")),
            makeButton("Add left port",
                (e, obj) => addPort("left")),
            makeButton("Add right port",
                (e, obj) => addPort("right")),
            makeButton("Add bottom port",
                (e, obj) => addPort("bottom"))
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

function swapOrder(port: go.Part) {
    let arr;
    if (port.panel) {
        arr = port.panel.itemArray;
        if (arr != null && arr.length >= 2 && port.part != null) {  // only if there are at least two ports!
            for (let i = 0; i < arr.length; i++) {
                if (arr[i].portId === port.portId) {
                    myDiagram.startTransaction("swap ports");
                    if (i >= arr.length - 1) i--;  // now can swap I and I+1, even if it's the last port
                    const newarr = arr.slice(0);  // copy Array
                    newarr[i] = arr[i + 1];  // swap items
                    newarr[i + 1] = arr[i];
                    // remember the new Array in the model
                    if ('_side' in port) {
                        myDiagram.model.setDataProperty(port.part.data, port._side + "Array", newarr);
                    }
                    if (port.part instanceof go.Node) {
                        port.part.findLinksConnected(newarr[i].portId).each(l => l.invalidateRoute());
                        port.part.findLinksConnected(newarr[i + 1].portId).each(l => l.invalidateRoute());
                    }
                    myDiagram.commitTransaction("swap ports");
                    break;
                }
            }
        }
    }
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

function removeAll(port: go.Part) {
    myDiagram.startTransaction("removePorts");
    let nodedata
    let side;

    if (port.part) {
        nodedata = port.part.data;
    }
    if ('_side' in port) {
        side = port._side;
    }  // there are four property names, all ending in "Array"
    myDiagram.model.setDataProperty(nodedata, side + "Array", []);  // an empty Array
    myDiagram.commitTransaction("removePorts");
}

function changeColor(port: go.Part) {
    myDiagram.startTransaction("colorPort");
    const data = port.data;
    myDiagram.model.setDataProperty(data, "portColor", getPortColor());
    myDiagram.commitTransaction("colorPort");
}

function getPortColor() {
    const portColors = ["#fae3d7", "#d6effc", "#ebe3fc", "#eaeef8", "#fadfe5", "#6cafdb", "#66d6d1"]
    return portColors[Math.floor(Math.random() * portColors.length)];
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

    // When copying a node, we need to copy the data that the node is bound to.
    // This JavaScript object includes properties for the node as a whole, and
    // four properties that are Arrays holding data for each port.
    // Those arrays and port data objects need to be copied too.
    // Thus Model.copiesArrays and Model.copiesArrayObjects both need to be true.

    // Link data includes the names of the to- and from- ports;
    // so the GraphLinksModel needs to set these property names:
    // linkFromPortIdProperty and linkToPortIdProperty.
}

window.addEventListener('DOMContentLoaded', init);