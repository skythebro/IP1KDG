using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

public class FlowEditorViewModel
{
    private string UserId { get; set; }
    private List<FlowNode> FlowNodes { get; set; }
    
    private string LinkDataArray { get; set; }
    private bool _firstLink = true;
    private bool _firstNode = true;
    private string _nodeDataArray = "";
    
    public string Json { get; set; }
    
    public FlowEditorViewModel(Flow flow)
    {
        Console.WriteLine("EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE"+flow.GetFlowNodes().Count);
        FlowNodes = flow.GetFlowNodes();
        Json = GetJson();
    }

    public string GetJson()
    {
        int x = 0;
        int height = 1;
        NodeToJson(FlowNodes[0], x, height);
        string json = "{ \"class\": \"go.GraphLinksModel\"," +
                      "\"copiesArrays\": true,\"copiesArrayObjects\": true," +
                      "\"linkFromPortIdProperty\": \"fromPort\"," +
                      "\"linkToPortIdProperty\": \"toPort\"," +
                      $"\"nodeDataArray\": [{_nodeDataArray}]," +
                      $"\"linkDataArray\": [{LinkDataArray}]}}";
        
        return json;
    }
    
    private void NodeToJson(FlowNode node, int x, int height)
    {
        int y = height * 100;
        
        if (!_firstNode)
        {
            _nodeDataArray += ",";
        }
        else
        {
            _firstNode = false;
        }
        switch (node)
        {
            case Title value:
                _nodeDataArray += TitleNodeToJson(value, x, y);
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes[(int)value.NextNodeId], x, y + 1);
                }
                 
                break;
            case Information value:
                _nodeDataArray += InformationNodeToJson(value, x, y);
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes[(int)value.NextNodeId], x, y + 1);
                }
                break;
            case Question value:
                List<int> totalNextNodes = new List<int>();
                if (value.GetAnswerNodes() != null)
                {
                    foreach (var answer in value.GetAnswerNodes())
                    {
                        if (answer.NextNodeId != null)
                        {
                            int nextNodeId = (int)answer.NextNodeId;
                            if (!totalNextNodes.Contains(nextNodeId))
                            {
                                totalNextNodes.Add(nextNodeId);
                            }
                        }
                    }
                }

                int totalNodes = totalNextNodes.Count();
                
                _nodeDataArray += QuestionNodeToJson(value, x + (totalNodes - 1) * 150 + (totalNodes - 2 * 50), y);
                for (int i = 0; i < totalNodes; i++)
                {
                    NodeToJson(FlowNodes[totalNextNodes[i]], x + i * 250, y + 1);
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
        Console.WriteLine(
            "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF\n Question with # answers: " +
            node._answerNodes.Count);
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
        if (!_firstLink)
        {
            LinkDataArray += ",";
        }
        else
        {
            _firstLink = false;
        }
        LinkDataArray += $"{{\"from\":{from}, \"to\":{to}, \"fromPort\":\"{fromPort}\", \"toPort\":\"\"}}";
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