using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using Phygital.DAL;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace Phygital.BL;

public class FlowManager : IFlowManager
{
    private readonly IFlowNodeRepository _repo;
    private readonly IThemeManager _themeManager;

    public FlowManager(IFlowNodeRepository repo, IThemeManager themeManager)
    {
        _repo = repo;
        _themeManager = themeManager;
    }

    public Flow GetFlow(int id)
    {
        return _repo.ReadFlow(id);
    }

    public IEnumerable<Flow> GetAllFlowsBySubplatform(int subplatformId)
    {
        return _repo.ReadAllFlowsBySubplatform(subplatformId);
    }

    public Flow AddAndReturnFlow(int subThemeId, string flowName, string flowDescription, string createdBy,
        bool linearFlow = true)
    {
        Flow flow;
        if (linearFlow)
        {
            flow = new LinearFlow(flowName, flowDescription, createdBy);
        }
        else
        {
            flow = new CircularFlow(flowName, flowDescription, createdBy);
        }

        flow.AddFlowNode(new Information(
            "Dit is de start van de flow pas deze tekst aan zodat het past bij de flow die je wilt maken."));

        var subTheme = _themeManager.GetSubTheme(subThemeId);
        subTheme.AddFlow(flow);

        _themeManager.ChangeSubTheme(subTheme);

        return flow;
    }

    public void ChangeFlow(Flow flow)
    {
        _repo.UpdateFlow(flow);
    }

    public void DeleteFlow(int id)
    {
        _repo.RemoveFlow(id);
    }

    public string GetFlowTitle(int flowId)
    {
        return _repo.ReadFlow(flowId).Name;
    }

    public async Task<List<NoteDto>> GetNotesForGuideAsync(ClaimsPrincipal userPrincipal, int flowId)
    {
        return await _repo.ReadNotesForGuideAsync(userPrincipal, flowId);
    }

    public void AddNote(string text, int flowNodeId, string userid, IdentityUser guide)
    {
        DateTime now = DateTime.Now;
        DateTime nowWithoutMilliseconds = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second,
            DateTimeKind.Local);

        FlowNode flowNode = _repo.ReadFlowNode(flowNodeId);

        if (flowNode == null)
        {
            throw new ArgumentException($"FlowNode with ID {flowNodeId} not found.");
        }

        Note note = new Note
        {
            Text = text,
            Time = nowWithoutMilliseconds,
            FlowNode = flowNode,
            FlowNodeId = flowNode.Id,
            GuideId = userid,
            Guide = (Guide)guide
        };

        _repo.CreateNote(note);
    }

    public void ChangeNote(int id, string text)
    {
        Note note = _repo.ReadNote(id);
        note.Text = text;
        _repo.UpdateNote(note);
    }

    public Question GetQuestion(int id)
    {
        return _repo.ReadQuestion(id);
    }

    public AnswerOption GetAnswerOption(int id)
    {
        return _repo.ReadAnswerOption(id);
    }

    public IEnumerable<AnswerOption> GetAllAnswerOptionsByQuestion(int questionId)
    {
        return _repo.ReadAllAnswerOptionsByQuestion(questionId);
    }

    public Information GetInformation(int id)
    {
        return _repo.ReadInformation(id);
    }

    public FlowNode GetFlowNode(int id)
    {
        return _repo.ReadFlowNode(id);
    }

    public Participation GetParticipation(int id)
    {
        return _repo.ReadParticipation(id);
    }

    public IEnumerable<Participation> GetAllParticipationsBySubplatform(int subplatformId)
    {
        return _repo.ReadAllParticipationsBySubplatform(subplatformId);
    }

    public IEnumerable<Participation> GetAllParticipationsByFlow(int flowId)
    {
        return _repo.ReadAllParticipationsByFlow(flowId);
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

    public Guide GetGuide(string id)
    {
        return _repo.ReadGuide(id);
    }

    public void AddParticipantEmail(string email, int subThemeId)
    {
        _repo.CreateParticipantEmail(new ParticipantEmail { SubThemeId = subThemeId, Email = email });
    }

    public bool CheckParticipantEmail(string mail, int subThemeId)
    {
        return _repo.ReadParticipantEmail(mail, subThemeId);
    }

    public IEnumerable<string> GetParticipantEmailsFromSubTheme(int subThemeId)
    {
        return _repo.ReadAllParticipantEmails(subThemeId);
    }


    private static int _yspacing = 200;
    private static string _color = "#6cafdb";
    private List<FlowNode> FlowNodes { get; set; }

    private string LinkDataArray { get; set; }
    private bool _firstLink = true;
    private bool _firstNode = true;
    private string _nodeDataArray = "";

    public JsonNode GetFlowAsJson(int id)
    {
        FlowNodes = GetFlow(id).FlowNodes;

        int x = 0;
        int y = 1;
        NodeToJson(FlowNodes[0], x, y);
        JsonNode json = JsonNode.Parse("{ \"class\": \"go.GraphLinksModel\"," +
                                       $"\"id\": {id}," +
                                       "\"copiesArrays\": true,\"copiesArrayObjects\": true," +
                                       "\"linkFromPortIdProperty\": \"fromPort\"," +
                                       "\"linkToPortIdProperty\": \"toPort\"," +
                                       $"\"nodeDataArray\": [{_nodeDataArray}]," +
                                       $"\"linkDataArray\": [{LinkDataArray}]}}");
        return json;
    }

    private void NodeToJson(FlowNode node, int x, int y)
    {
        y++;

        bool drawNode = !_nodeDataArray.Contains("\"key\":" + node.Id);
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
                    NodeToJson(FlowNodes.Find(n => n.Id == value.NextNodeId), x, y);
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
                    NodeToJson(FlowNodes.Find(n => n.Id == totalNextNodes[i]), x + i * 250, y);
                }

                break;
        }
    }

    private string TitleOrInformationNodeToJson(Information node, int x, int y)
    {
        string nodeText = node.GetText() != null
            ? String.Join(" ",
                node.GetText().Trim().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            : "";

        if (node.NextNodeId != null)
        {
            AddLink(node.Id, (int)node.NextNodeId, "1");
        }

        return $"{{\"key\":{node.Id}, \"name\":\"{nodeText}\", \"loc\":\"{x} {y * _yspacing}\"," +
               $"\"bottomArray\":[ {{\"portColor\":\"{_color}\", \"portId\":\"1\", \"portText\":\"{node.GetType().Name} Node\"}} ]," +
               $"\"category\": \"{node.GetType().Name}\" }}";
    }

    private string QuestionNodeToJson(Question node, int x, int y)
    {
        string answerNodes = "";
        bool firstAnswer = true;
        foreach (var answer in node.AnswerNodes)
        {
            if (firstAnswer)
            {
                answerNodes +=
                    $"{{\"portColor\":\"{_color}\", \"portId\":\"{answer.Id}\", \"portText\":\"{answer.GetText()}\"}}";
                firstAnswer = false;
            }
            else
            {
                answerNodes +=
                    $", {{\"portColor\":\"{_color}\", \"portId\":\"{answer.Id}\", \"portText\":\"{answer.GetText()}\"}}";
            }

            if (answer.NextNodeId != null)
            {
                AddLink(node.Id, (int)answer.NextNodeId, answer.Id.ToString());
            }
        }

        string questionText = $"{{\"key\":{node.Id}, \"name\":\"{node.GetQuestionText()}\", " +
                              $"\"loc\":\"{x} {y * _yspacing}\"," +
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

    HashSet<int> _visitedNodes = new HashSet<int>();

    public void SaveFlow(int id, string json, string flowTitle)
    {
        Flow flow = GetFlow(id);
        flow.Name = flowTitle;
        ChangeFlow(flow);
        try
        {
            JsonDocument jsonDoc = JsonDocument.Parse(json);
            JsonElement[] nodeDataArray = jsonDoc.RootElement.GetProperty("nodeDataArray").EnumerateArray().ToArray();
            JsonElement[] linkDataArray = jsonDoc.RootElement.GetProperty("linkDataArray").EnumerateArray().ToArray();

            List<FlowNode> flowNodes = new List<FlowNode>();
            foreach (JsonElement node in nodeDataArray)
            {
                if (node.GetProperty("key").ValueKind == JsonValueKind.Number)
                {
                    if (!flowNodes.Any(n => Equals(n.Id, node.GetProperty("key").GetInt32())))
                    {
                        SaveFlowNode(node);
                    }
                }
                else if (node.GetProperty("key").ValueKind == JsonValueKind.String)
                {
                    string nodeIdString = node.GetProperty("key").GetString();
                    if (nodeIdString.Length > 2)
                    {
                        nodeIdString = nodeIdString.Substring(0, 2); // Only take the first two characters
                    }

                    int nodeId = int.Parse(nodeIdString);
                    if (!flowNodes.Any(n => Equals(n.Id, nodeId)))
                    {
                        SaveFlowNode(node);
                    }
                }
            }

            int[] FindNextNodeIds(int arrayId)
            {
                JsonElement[] links = linkDataArray.Where(l =>
                {
                    if (l.GetProperty("from").ValueKind == JsonValueKind.Number)
                    {
                        if (nodeDataArray[arrayId].GetProperty("key").ValueKind == JsonValueKind.Number)
                        {
                            return l.GetProperty("from").GetInt32() == nodeDataArray[arrayId].GetProperty("key").GetInt32();
                        }else if (nodeDataArray[arrayId].GetProperty("key").ValueKind == JsonValueKind.String)
                        {
                            string keyIdString = nodeDataArray[arrayId].GetProperty("key").GetString();
                            if (keyIdString.Length > 2)
                            {
                                keyIdString = keyIdString.Substring(0, 2); // Only take the first two characters
                            }

                            int keyId = int.Parse(keyIdString);
                            return l.GetProperty("from").GetInt32() == keyId;
                        }
                    }
                    else if (l.GetProperty("from").ValueKind == JsonValueKind.String)
                    {
                        string fromIdString = l.GetProperty("from").GetString();
                        if (fromIdString.Length > 2)
                        {
                            fromIdString = fromIdString.Substring(0, 2); // Only take the first two characters
                        }

                        int fromId = int.Parse(fromIdString);
                        if (nodeDataArray[arrayId].GetProperty("key").ValueKind == JsonValueKind.Number)
                        {
                            return fromId == nodeDataArray[arrayId].GetProperty("key").GetInt32();
                        }
                        else if (nodeDataArray[arrayId].GetProperty("key").ValueKind == JsonValueKind.String)
                        {
                            string keyIdString = nodeDataArray[arrayId].GetProperty("key").GetString();
                            if (keyIdString.Length > 2)
                            {
                                keyIdString = keyIdString.Substring(0, 2); // Only take the first two characters
                            }

                            int keyId = int.Parse(keyIdString);
                            return fromId == keyId;
                        }
                        return false;
                    }

                    return false;
                }).ToArray();
                return links.Select(l =>
                {
                    if (l.GetProperty("to").ValueKind == JsonValueKind.String)
                    {
                        string str = l.GetProperty("to").GetString();
                        return str.Length >= 2 ? int.Parse(str.Substring(0, 2)) : int.Parse(str);
                    }
                    else
                    {
                        return l.GetProperty("to").GetInt32();
                    }
                }).ToArray();
            }

            foreach (JsonElement nodeElement in nodeDataArray)
            {
                FlowNode node = null;
                if (nodeElement.GetProperty("key").ValueKind == JsonValueKind.Number)
                {
                    node = flowNodes.Find(n => n.Id == nodeElement.GetProperty("key").GetInt32());
                }
                else if (nodeElement.GetProperty("key").ValueKind == JsonValueKind.String)
                {
                    string nodeIdString = nodeElement.GetProperty("key").GetString();
                    if (nodeIdString.Length > 2)
                    {
                        nodeIdString = nodeIdString.Substring(0, 2); // Only take the first two characters
                    }

                    int nodeId = int.Parse(nodeIdString);
                    node = flowNodes.Find(n => n.Id == nodeId);
                }

                if (node != null)
                {
                    JsonElement[] links = linkDataArray.Where(l =>
                    {
                        if (l.GetProperty("from").ValueKind == JsonValueKind.Number)
                        {
                            return l.GetProperty("from").GetInt32() == node.Id;
                        }
                        else if (l.GetProperty("from").ValueKind == JsonValueKind.String)
                        {
                            string fromIdString = l.GetProperty("from").GetString();
                            if (fromIdString.Length > 2)
                            {
                                fromIdString = fromIdString.Substring(0, 2); // Only take the first two characters
                            }

                            int fromId = int.Parse(fromIdString);
                            return fromId == node.Id;
                        }

                        return false;
                    }).ToArray();
                    switch (node)
                    {
                        case Question question:
                            var answernodes = question.GetAnswerNodes().ToList();
                            int i = 0;
                            foreach (JsonElement link in links)
                            {
                                int to = 0;
                                if (link.GetProperty("to").ValueKind == JsonValueKind.Number)
                                {
                                    to = link.GetProperty("to").GetInt32();
                                }
                                else if (link.GetProperty("to").ValueKind == JsonValueKind.String)
                                {
                                    string toIdString = link.GetProperty("to").GetString();
                                    if (toIdString.Length > 2)
                                    {
                                        toIdString = toIdString.Substring(0, 2); // Only take the first two characters
                                    }
                                    to = int.Parse(toIdString);
                                }
                                answernodes[i].NextNode = flowNodes.Find(n => Equals(n.Id, to));
                                answernodes[i].NextNodeId = to;
                                i++;
                            }

                            break;
                        case Title title:
                            int[] nextNodeIdsTitle = FindNextNodeIds(Array.IndexOf(nodeDataArray, nodeElement));
                            title.NextNodeId = nextNodeIdsTitle.Length > 0 ? nextNodeIdsTitle[0] : null;
                            title.NextNode = flowNodes.Find(n => Equals(n.Id, title.NextNodeId));
                            break;
                        case Information info:
                            int[] nextNodeIdsInfo = FindNextNodeIds(Array.IndexOf(nodeDataArray, nodeElement));
                            info.NextNodeId = nextNodeIdsInfo.Length > 0 ? nextNodeIdsInfo[0] : null;
                            info.NextNode = flowNodes.Find(n => Equals(n.Id, info.NextNodeId));
                            break;
                    }
                }
            }


            void SaveFlowNode(JsonElement node)
            {
                string nodeIdString;
                int nodeId;
                if (node.GetProperty("key").ValueKind == JsonValueKind.Number)
                {
                    nodeIdString = node.GetProperty("key").GetInt32().ToString();
                    nodeId = int.Parse(nodeIdString);
                }
                else
                {
                    nodeIdString = node.GetProperty("key").GetString();
                    if (nodeIdString.Length > 2)
                    {
                        nodeIdString = nodeIdString.Substring(0, 2); // Only take the first two characters
                        nodeId = int.Parse(nodeIdString);
                    }
                    else
                    {
                        nodeId = int.Parse(nodeIdString);
                    }
                }

                string category = node.GetProperty("category").GetString();

                // If the node has already been visited, return the visited node if updateNextNodeId is true
                if (_visitedNodes.Contains(nodeId))
                {
                    return;
                }

                // Mark the node as visited
                _visitedNodes.Add(nodeId);

                FlowNode newNode = null;

                switch (category)
                {
                    case "Title":
                        Title newTitle = new Title(node.GetProperty("name").GetString());
                        newTitle.Id = nodeId;
                        newNode = newTitle;
                        break;
                    case "Information":
                        Information newInfo = new Information(node.GetProperty("name").GetString());
                        newInfo.Id = nodeId;
                        newNode = newInfo;
                        break;
                    case "Question":
                        QuestionType qType;
                        Enum.TryParse(node.GetProperty("type").GetString(), out qType);
                        Question newQuestion = new Question(qType, node.GetProperty("name").GetString());
                        newQuestion.Id = nodeId;

                        foreach (JsonElement port in node.GetProperty("bottomArray").EnumerateArray())
                        {
                            AnswerOption newAnswer = new AnswerOption(port.GetProperty("portText").GetString());
                            string portId = port.GetProperty("portId").GetString();
                            if (portId.Contains('-'))
                            {
                                portId = "0";
                            }
                            newAnswer.Id = Int32.Parse(portId);
                            
                            newAnswer.QuestionId = newQuestion.Id;
                            newAnswer.Question = newQuestion;
                            newQuestion.AddAnswer(newAnswer);
                        }

                        newNode = newQuestion;
                        break;
                }

                if (newNode != null)
                {
                    flowNodes.Add(newNode);
                }
            }


            _repo.SetFlowNodes(id, flowNodes);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e);
        }
    }
}