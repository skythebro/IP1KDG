using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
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

    public void AddParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.CreateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }

    public void ChangeParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.UpdateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }

    private static int Yspacing = 200;
    private static int Xspacing = 50;
    private List<FlowNode> FlowNodes { get; set; }

    private string LinkDataArray { get; set; }
    private bool _firstLink = true;
    private bool _firstNode = true;
    private string _nodeDataArray = "";

    public string GetFlowAsJson(int id)
    {
        FlowNodes = GetFlow(id)._flowNodes;

        int x = 0;
        int y = 1;
        NodeToJson(FlowNodes[0], x, y);
        string json = "{ \"class\": \"go.GraphLinksModel\"," +
                      $"\"id\": {id}," +
                      "\"copiesArrays\": true,\"copiesArrayObjects\": true," +
                      "\"linkFromPortIdProperty\": \"fromPort\"," +
                      "\"linkToPortIdProperty\": \"toPort\"," +
                      $"\"nodeDataArray\": [{_nodeDataArray}]," +
                      $"\"linkDataArray\": [{LinkDataArray}]}}";
        return json;
    }

    private void NodeToJson(FlowNode node, int x, int y)
    {
        y++;

        bool drawNode = !_nodeDataArray.Contains("\"key\":" + node._id);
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
            case Information value:
                if (drawNode)
                {
                    if (node is Title)
                    {
                        value = (Title)value;
                    }

                    _nodeDataArray += TitleOrInformationNodeToJson(value, x, y - 1);
                }

                if (value.NextNodeId != null)
                {
                    NodeToJson(FlowNodes.Find(n => n._id == value.NextNodeId), x, y);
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
                    _nodeDataArray += QuestionNodeToJson(value,
                        x + (totalNodes > 0 ? totalNodes - 1 : 0) * 150 + (totalNodes > 1 ? totalNodes - 2 : 0) * 50,
                        y - 1);
                }

                for (int i = 0; i < totalNodes; i++)
                {
                    NodeToJson(FlowNodes.Find(n => n._id == totalNextNodes[i]), x + i * 250, y);
                }

                break;
        }
    }

    private string TitleOrInformationNodeToJson(Information node, int x, int y)
    {
        if (node.NextNodeId != null)
        {
            AddLink(node._id, (int)node.NextNodeId);
        }

        string nodeText = node.GetText() != null
            ? String.Join(" ",
                node.GetText().Trim().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            : "";


        return $"{{\"key\":{node._id}, \"name\":\"{nodeText}\", \"loc\":\"{x} {y * Yspacing}\"," +
               $"\"bottomArray\":[  ]," +
               $"\"category\": \"{node.GetType().Name}\" }}";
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
                answerNodes +=
                    $"{{\"portColor\":\"{color}\", \"portId\":\"{answer._id}\", \"portText\":\"{answer.GetText()}\"}}";
                firstAnswer = false;
            }
            else
            {
                answerNodes +=
                    $", {{\"portColor\":\"{color}\", \"portId\":\"{answer._id}\", \"portText\":\"{answer.GetText()}\"}}";
            }

            if (answer.NextNodeId != null)
            {
                AddLink(node._id, (int)answer.NextNodeId, answer._id.ToString());
            }
        }

        string questionText = $"{{\"key\":{node._id}, \"name\":\"{node.GetQuestionText()}\", " +
                              $"\"loc\":\"{x} {y * Yspacing}\"," +
                              $"\"bottomArray\":[ {answerNodes} ]," +
                              $"\"category\": \"Question\"," +
                              $"\"type\": \"{node.GetQuestionType()}\"}}";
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


    public void SaveFlow(int id, string json)
    {
        try
        {
            Console.WriteLine("Starting (Json -> Flow) parsing");
            JsonDocument jsonDoc = JsonDocument.Parse(json);
            JsonElement[] nodeDataArray = jsonDoc.RootElement.GetProperty("nodeDataArray").EnumerateArray().ToArray();
            JsonElement[] linkDataArray = jsonDoc.RootElement.GetProperty("linkDataArray").EnumerateArray().ToArray();

            List<FlowNode> flowNodes = new List<FlowNode>();

            foreach (JsonElement node in nodeDataArray)
            {
                if (flowNodes.Any(n => Equals(n._id, node.GetProperty("key").GetInt32())))
                {
                    SaveFlowNode(node);
                }

                Console.WriteLine("FLOWNODE COUNT: " + flowNodes.Count);
            }

            int[] FindNextNodeIds(int arrayId)
            {
                JsonElement[] links = linkDataArray.Where(l =>
                        Equals(l.GetProperty("from").GetInt32(), nodeDataArray[arrayId].GetProperty("to").GetInt32()))
                    .ToArray();
                return links.Select(l => l.GetProperty("to").GetInt32()).ToArray();
            }

            void SaveFlowNode(JsonElement node)
            {
                int[] nextNodeIds = FindNextNodeIds(Array.IndexOf(nodeDataArray, node));
                string category = node.GetProperty("category").GetString();
                switch (category)
                {
                    case "Title":
                        Title newTitle = new Title(node.GetProperty("name").GetString());
                        newTitle._id = node.GetProperty("key").GetInt32();
                        newTitle.NextNodeId = nextNodeIds.Length > 0 ? nextNodeIds[0] : null;
                        flowNodes.Add(newTitle);
                        break;
                    case "Information":
                        Information newInfo = new Information(node.GetProperty("name").GetString());
                        newInfo._id = node.GetProperty("key").GetInt32();
                        newInfo.NextNodeId = nextNodeIds.Length > 0 ? nextNodeIds[0] : null;
                        flowNodes.Add(newInfo);
                        break;
                    case "Question":
                        QuestionType qType;
                        QuestionType.TryParse(node.GetProperty("type").GetString(), out qType);
                        Question newQuestion = new Question(qType, node.GetProperty("name").GetString());
                        flowNodes.Add(newQuestion);
                        int thisNodeIndex = flowNodes.FindIndex(n => Equals(n._id, node.GetProperty("key").GetInt32()));

                        foreach (JsonElement port in node.GetProperty("bottomArray").EnumerateArray())
                        {
                            int to = port.GetProperty("to").GetInt32();
                            FlowNode nextNode = flowNodes.Find(n => Equals(n._id, to));

                            if (Equals(nextNode, flowNodes.DefaultIfEmpty()) || nextNode == null)
                            {
                                SaveFlowNode(nodeDataArray.First(n => Equals(n.GetProperty("key").GetInt32(), to)));
                            }

                            newQuestion.AddAnswer(new AnswerOption(port.GetProperty("portText").GetString(), nextNode));
                        }

                        break;
                }
            }
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e);
        }
    }
}