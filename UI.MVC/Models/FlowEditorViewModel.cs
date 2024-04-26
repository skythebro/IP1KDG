using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

public class FlowEditorViewModel
{
    private static int Yspacing = 150;
    private static int Xspacing = 50;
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
        string temp = GetJson();
        Console.WriteLine(temp);
        Json = temp;
    }

    public string GetJson()
    {
        Console.WriteLine(FlowNodes.ToArray().Length);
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
        Console.WriteLine("Loop "+y + "\n Node: "+node);
        y++;

        bool drawNode = !_nodeDataArray.Contains("\"key\":"+node._id);
        if (drawNode)
        {
            if (!_firstNode)
            {
                _nodeDataArray += ",";
            }
            else
            {
                _firstNode = false;
            }
        }
        
        switch (node)
        {
            case Title value:
                if (drawNode)
                {
                    _nodeDataArray += TitleNodeToJson(value, x, y-1);
                    Console.WriteLine("NextNode: "+value.NextNodeId);
                }
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes.Find( n => n._id == value.NextNodeId), x, y);
                }
                 
                break;
            case Information value:
                if (drawNode)
                {   
                    _nodeDataArray += InformationNodeToJson(value, x, y-1);
                    Console.WriteLine("NextNode: "+value.NextNodeId);
                }
                
                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes.Find( n => n._id == value.NextNodeId), x, y);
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
                
                if (drawNode)
                {
                    _nodeDataArray += QuestionNodeToJson(value, x + (totalNodes > 0 ? totalNodes - 1: 0) * 150 + (totalNodes > 1? totalNodes - 2: 0) * 50, y-1);
                }
                for (int i = 0; i < totalNodes; i++)
                {
                    NodeToJson(FlowNodes.Find( n => n._id == totalNextNodes[i]), x + i * 250, y);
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
        
        return $"{{\"key\":{node._id}, \"name\":\"{node.GetText()}\", \"loc\":\"{x} {y * Yspacing}\"," +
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

        string nodeText = node.GetText() != null ?
            String.Join(" ", node.GetText().Trim().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)) : "";
        if (nodeText.Length > 50)
        {
            nodeText = nodeText.Substring(0, 50);
            nodeText += "...";
        }

        return $"{{\"key\":{node._id}, \"name\":\"{nodeText}"+
               $"\", \"loc\":\"{x} {y * Yspacing}\"," +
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
        string questionText = $"{{\"key\":{node._id}, \"name\":\"{node.GetQuestionText()}\", " +
                              $"\"loc\":\"{x} {y * Yspacing}\"," +
                              $"\"leftArray\":[  ]," +
                              $"\"topArray\":[  ]," +
                              $"\"bottomArray\":[ {answerNodes} ]," +
                              $"\"rightArray\":[  ]," +
                              $"\"category\": \"Question\" }}";
        return questionText;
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
}