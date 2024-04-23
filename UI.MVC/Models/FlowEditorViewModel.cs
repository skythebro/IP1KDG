using Domain.Flows.FlowComponents;
using Attribute = Org.BouncyCastle.Asn1.Cms.Attribute;

namespace UI.MVC.Models;

public class FlowEditorViewModel
{
    private string userId { get; set; }
    private SortedDictionary<int, FlowNode> _flowNodes { get; set; }
    
    private string linkDataArray { get; set; }
    private bool firstLink = true;
    private bool firstNode = true;
    private string nodeDataArray = "";
    
    public FlowEditorViewModel()
    {
        _flowNodes = new SortedDictionary<int, FlowNode>();
        FlowToJson();
    }

    private string FlowToJson()
    {
        int x = 0;
        int height = 1;
        NodeToJson(_flowNodes[0], x, height);
        string json = "{ \"class\": \"go.GraphLinksModel\"," +
                      "\"copiesArrays\": true,\"copiesArrayObjects\": true," +
                      "\"linkFromPortIdProperty\": \"fromPort\"," +
                      "\"linkToPortIdProperty\": \"toPort\"," +
                      $"\"nodeDataArray\": [{nodeDataArray}]," +
                      $"\"linkDataArray\": [{linkDataArray}]}}";
        
        return json;
    }
    
    private void NodeToJson(FlowNode node, int x, int height)
    {
        int y = height * 100;
        
        if (!firstNode)
        {
            nodeDataArray += ",";
        }
        else
        {
            firstNode = false;
        }
        switch (node)
        {
            case Title value:
                nodeDataArray += TitleNodeToJson(value, x, y);
                if (value.NextNodeId != null)
                {
                    NodeToJson(_flowNodes[(int)value.NextNodeId], x, y + 1);
                }
                 
                break;
            case Information value:
                nodeDataArray += InformationNodeToJson(value, x, y);
                NodeToJson(_flowNodes[(int)value.NextNodeId], x, y + 1);
                break;
            case Question value:
                List<int> totalNextNodes = new List<int>();
                if (value.GetAnswerNodes() != null)
                {
                    foreach (var answer in value.GetAnswerNodes())
                    {
                        int nextNodeId = (int)answer.NextNodeId;
                        if (!totalNextNodes.Contains(nextNodeId))
                        {
                            totalNextNodes.Add(nextNodeId);
                        }
                    }
                }

                int totalNodes = totalNextNodes.Count();
                
                nodeDataArray += QuestionNodeToJson(value, x + (totalNodes - 1) * 150 + (totalNodes - 2 * 50), y);
                for (int i = 0; i < totalNodes; i++)
                {
                    NodeToJson(_flowNodes[totalNextNodes[i]], x + i * 250, y + 1);
                }
                break;
        }
    }
    
    private string TitleNodeToJson(Title node, int x, int y)
    {
        if (node.NextNodeId != null)
        {
            AddLink(node._id, (int)node.NextNodeId);
        }
        
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetText()}\", \"loc\":\"{x} {y}\"," +
               $"\"leftArray\":[  ]," +
               $"\"topArray\":[  ]," +
               $"\"bottomArray\":[  ]," +
               $"\"rightArray\":[  ]," +
               $"\"category\": \"Title\" }}";
    }
    private string InformationNodeToJson(Information node, int x, int y)
    {
        if (node.NextNodeId != null)
        {
            AddLink(node._id, (int)node.NextNodeId);
        }
        
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetText()}\", \"loc\":\"{x} {y}\"," +
               $"\"leftArray\":[  ]," +
               $"\"topArray\":[  ]," +
               $"\"bottomArray\":[  ]," +
               $"\"rightArray\":[  ]," +
               $"\"category\": \"Information\" }}";
    }
    private string QuestionNodeToJson(Question node, int x, int y)
    {
        string color = "#6cafdb"; // blue
        string answerNodes = "";
        bool firstAnswer = true;
        foreach (var answer in node._answerNodes)
        {
            if (firstAnswer)
            {
                answerNodes += $"{{\"portColor\":\"{color}\", \"portId\":\"{answer._id}\"}}";
                firstAnswer = false;
            }
            else
            {
                answerNodes += $", {{\"portColor\":\"{color}\", \"portId\":\"{answer._id}\"}}";
            }

            if (answer.NextNodeId != null)
            {
                AddLink(node._id, (int)answer.NextNodeId, answer._id.ToString());
            }
        }
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetQuestionText()}\", \"loc\":\"{x} {y}\"," +
               $"\"leftArray\":[  ]," +
               $"\"topArray\":[  ]," +
               $"\"bottomArray\":[ {answerNodes} ]," +
               $"\"rightArray\":[  ]," +
               $"\"category\": \"Question\" }}";
    }

    private void AddLink(int from, int to, string fromPort = "")
    {
        if (!firstLink)
        {
            linkDataArray += ",";
        }
        else
        {
            firstLink = false;
        }
        linkDataArray += $"{{\"from\":{from}, \"to\":{to}, \"fromPort\":\"{fromPort}\", \"toPort\":\"\"}}";
    }
    /*
     "key":1, "name":"Title", "loc":"100 100",
 "leftArray":[  ],
 "topArray":[  ],
 "bottomArray":[ {"portColor":"#ebe3fc", "portId":"bottom0"} ],
 "rightArray":[  ],
 "category": "Title" },
{"key":2, "name":"Information", "loc":"100 200",
 "leftArray":[  ],
 "topArray":[  ],
 "bottomArray":[ {"portColor":"#eaeef8", "portId":"bottom0"} ],
 "rightArray":[  ],
 "category": "Information" },
{"key":3, "name":"Question 1", "loc":"20 350",
 "leftArray":[  ],
 "topArray":[  ],
 "bottomArray":[ {"portColor":"#6cafdb", "portId":"bottom0"} ],
 "rightArray":[  ],
 "category": "Question" },
{"key":4, "name":"Question 2", "loc":"180 350",
 "leftArray":[  ],
 "topArray":[  ],
 "bottomArray":[ {"portColor":"#6cafdb", "portId":"bottom0"} ],
 "rightArray":[  ] }
 ],
  "linkDataArray": [
{"from":1, "to":2, "fromPort":"bottom0", "toPort":""},
{"from":2, "to":3, "fromPort":"bottom0", "toPort":""},
{"from":2, "to":4, "fromPort":"bottom0", "toPort":""}]}*/
}