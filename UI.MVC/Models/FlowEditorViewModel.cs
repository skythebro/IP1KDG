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
        FlowNodes = flow.GetFlowNodes();
        Json = GetJson();
    }

    public string GetJson()
    {
        int x = 0;
        int y = 1;
        NodeToJson(FlowNodes[0], x, y);
        string json = "{ \"class\": \"go.GraphLinksModel\"," +
                      "\"copiesArrays\": true,\"copiesArrayObjects\": true," +
                      "\"linkFromPortIdProperty\": \"fromPort\"," +
                      "\"linkToPortIdProperty\": \"toPort\"," +
                      $"\"nodeDataArray\": [{_nodeDataArray}]," +
                      $"\"linkDataArray\": [{LinkDataArray}]}}";
        
        return json;
    }
    
    private void NodeToJson(FlowNode node, int x, int y)
    {
        Console.WriteLine(node.GetType() + "  " + node._id + "  " + x + "  " + y);
        y++;
        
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
                _nodeDataArray += TitleNodeToJson(value, x, y-1);
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes[(int)value.NextNodeId], x, y);
                }
                 
                break;
            case Information value:
                _nodeDataArray += InformationNodeToJson(value, x, y-1);
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes[(int)value.NextNodeId], x, y);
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
                
                _nodeDataArray += QuestionNodeToJson(value, x + (totalNodes > 0 ? totalNodes - 1: 0) * 150 + (totalNodes > 1? totalNodes - 2: 0) * 50, y-1);
                for (int i = 0; i < totalNodes; i++)
                {
                    Console.WriteLine("height: "+ (y + 1));
                    NodeToJson(FlowNodes[totalNextNodes[i]], x + i * 250, y);
                }
                break;
        }
    }
    
    private string TitleNodeToJson(Title node, int x, int y)
    {
        Console.WriteLine("Title: " + node.GetText());
        if (node.NextNodeId != null)
        {
            AddLink(node._id, (int)node.NextNodeId);
        }
        
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetText()}\", \"loc\":\"{x} {y * 100}\"," +
               $"\"leftArray\":[  ]," +
               $"\"topArray\":[  ]," +
               $"\"bottomArray\":[  ]," +
               $"\"rightArray\":[  ]," +
               $"\"category\": \"Title\" }}";
    }
    private string InformationNodeToJson(Information node, int x, int y)
    {
        Console.WriteLine("Information: " + node.GetText());
        if (node.NextNodeId != null)
        {
            AddLink(node._id, (int)node.NextNodeId);
        }
        
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetText().Trim().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)}"+
                $"\", \"loc\":\"{x} {y * 100}\"," +
               $"\"leftArray\":[  ]," +
               $"\"topArray\":[  ]," +
               $"\"bottomArray\":[  ]," +
               $"\"rightArray\":[  ]," +
               $"\"category\": \"Information\" }}";
    }
    private string QuestionNodeToJson(Question node, int x, int y)
    {
        Console.WriteLine(
            "Question with # answers: " +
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
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetQuestionText()}\", \"loc\":\"{x} {y * 100}\"," +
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