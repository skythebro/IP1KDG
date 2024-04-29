using System.Security.Claims;
using DAL;
using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Projects;
using Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace BL;

public class FlowManager : IFlowManager
{
    private readonly IFlowNodeRepository _repo;
    private readonly UserManager<IdentityUser> _userManager;
    public FlowManager(IFlowNodeRepository repo)
    {
        _repo = repo;
    }

    public SubTheme GetSubTheme(int id)
    {
        return _repo.ReadSubTheme(id);
    }

    public IEnumerable<SubTheme> GetAllSubThemes()
    {
        return _repo.ReadAllSubThemes();

    }

    public void AddSubTheme(SubTheme subTheme)
    {
        _repo.CreateSubTheme(subTheme);
    }

    public void ChangeSubTheme(SubTheme subTheme)
    {
        _repo.UpdateSubTheme(subTheme);
    }

    public void DeleteSubTheme(SubTheme subTheme)
    {
        _repo.RemoveSubTheme(subTheme);
    }

    public Flow GetFlow(int id)
    {
        return _repo.ReadFlow(id);
    }

    public IEnumerable<Flow> GetAllFlows()
    {
        return _repo.ReadAllFlows();
    }

    public void AddFlow(Flow flow)
    {
        _repo.CreateFlow(flow);
    }

    public void ChangeFlow(Flow flow)
    {
        _repo.UpdateFlow(flow);
    }

    public Note GetNote(int id)
    {
        return _repo.ReadNote(id);
    }

    public IEnumerable<Note> GetAllNotes()
    {
        return _repo.ReadAllNotes();
    }

    public void AddNote(string text, FlowNode flowNode, IdentityUser user)
    {
        DateTime now = DateTime.Now;
        DateTime nowWithoutMilliseconds = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
        _repo.CreateNote(new Note()
        {
            _text = text,
            _time = nowWithoutMilliseconds,
            _flowNode = flowNode,
            guide = (Guide)user
            
        });
    }

    public void ChangeNote(int id, string text)
    {
        Note note = _repo.ReadNote(id);
        note._text = text;
        _repo.UpdateNote(note);
    }

    public Question GetQuestion(int id)
    {
        return _repo.ReadQuestion(id);
    }

    public IEnumerable<Question> GetAllQuestions()
    {
        return _repo.ReadAllQuestions();
    }

    public void AddQuestion(QuestionType type)
    {
        _repo.CreateQuestion(new Question(type));
    }

    public AnswerOption GetAnswerOption(int id)
    {
        return _repo.ReadAnswerOption(id);
    }

    public IEnumerable<AnswerOption> GetAllAnswerOptions()
    {
        return _repo.ReadAllAnswerOptions();
    }

    public void AddAnswerOption(string? answer)
    {
        _repo.CreateAnswerOption(new AnswerOption(answer));
    }

    public Information GetInformation(int id)
    {
        return _repo.ReadInformation(id);
    }

    public IEnumerable<Information> GetAllInformation()
    {
        return _repo.ReadAllInformation();
    }

    public void AddInformation(string? text)
    {
        _repo.CreateInformation(new Information(text));
    }

    public FlowNode GetFlowNode(int id)
    {
        return _repo.ReadFlowNode(id);
    }

    public IEnumerable<FlowNode> GetAllFlowNodes()
    {
        return _repo.ReadAllFlowNodes();
    }

    public void AddFlowNode(NodeTypes type)
    {
        switch (type)
        {
            case NodeTypes.Question:
                _repo.CreateFlowNode(new Question());
                break;
            case NodeTypes.Information:
                _repo.CreateFlowNode(new Information());
                break;
            case NodeTypes.Title:
                _repo.CreateFlowNode(new Title());
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }

    public Participation GetParticipation(int id)
    {
        return _repo.ReadParticipation(id);
    }

    public IEnumerable<Participation> GetAllParticipations()
    {
        return _repo.ReadAllParticipations();
    }

    public void AddParticipation(Participation participation)
    {
        _repo.CreateParticipation(participation);
    }
    
    public void ChangeParticipation(Participation participation)
    {
        _repo.UpdateParticipation(participation);
    }

    public ParticipationQuestionAnswer GetParticipationQuestionAnswer(int id)
    {
        return _repo.ReadParticipationQuestionAnswer(id);
    }

    public IEnumerable<ParticipationQuestionAnswer> GetAllParticipationQuestionAnswers()
    {
        return _repo.ReadAllParticipationQuestionAnswers();
    }

    public void AddParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _repo.CreateParticipationQuestionAnswer(participationQuestionAnswer);
    }

    public void ChangeParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _repo.UpdateParticipationQuestionAnswer(participationQuestionAnswer);
    }
    
    public ParticipationQuestionAnswerOption GetParticipationQuestionAnswerOption(int id)
    {
        return _repo.ReadParticipationQuestionAnswerOption(id);
    }

    public IEnumerable<ParticipationQuestionAnswerOption> GetAllParticipationQuestionAnswerOptions()
    {
        return _repo.ReadAllParticipationQuestionAnswerOptions();
    }

    public void AddParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.CreateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }

    public void ChangeParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.UpdateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }
    
    private static int Yspacing = 150;
    private static int Xspacing = 50;
    private List<FlowNode> FlowNodes { get; set; }
    
    private string LinkDataArray { get; set; }
    private bool _firstLink = true;
    private bool _firstNode = true;
    private string _nodeDataArray = "";
    
    public string GetFlowAsJson(int id)
    {
        FlowNodes = GetFlow(id)._flowNodes;
        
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
        Console.WriteLine(json);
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