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

    public IEnumerable<Flow> GetAllFlows()
    {
        return _repo.ReadAllFlows();
    }

    public void AddFlow(Flow flow)
    {
        _repo.CreateFlow(flow);
    }

    public Flow AddAndReturnFlow(int subThemeId, string flowName, string flowDescription, string createdBy, bool linearFlow = true)
    {
        Flow flow;
        if (linearFlow)
        {
            flow  = new LinearFlow(flowName, flowDescription, createdBy);
        }else
        {
            flow = new CircularFlow(flowName, flowDescription, createdBy);
        }
        flow.AddFlowNode(new Information("Dit is de start van de flow pas deze tekst aan zodat het past bij de flow die je wilt maken."));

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
    

    public Note GetNote(int id)
    {
        return _repo.ReadNote(id);
    }

    public IEnumerable<Note> GetAllNotes()
    {
        return _repo.ReadAllNotes();
    }

    public void AddNote(string text, int flowNodeId, string userid, IdentityUser guide)
    {
        DateTime now = DateTime.Now;
        DateTime nowWithoutMilliseconds = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second,
            DateTimeKind.Local);

        // Fetch the existing FlowNode entity from the database based on its ID
        FlowNode flowNode = _repo.ReadFlowNode(flowNodeId);

        if (flowNode == null)
        {
            // Handle the case where the FlowNode with the specified ID is not found
            // (e.g., throw an exception, log an error, or handle it based on your application logic)
            throw new ArgumentException($"FlowNode with ID {flowNodeId} not found.");
        }

        // Create the Note entity with the retrieved FlowNode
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

    public void AddAnswerOption(string answer)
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

    public void AddInformation(string text)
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

    public Guide GetGuide(string id)
    {
        return _repo.ReadGuide(id);
    }

    public IEnumerable<Guide> GetAllGuides(string id)
    {
        return _repo.ReadAllGuides();
    }

    public void ChangeGuide(Guide guide)
    {
        _repo.UpdateGuide(guide);
    }

    public void ChangeManager(Manager manager)
    {
        _repo.UpdateManager(manager);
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
    

    private static int Yspacing = 200;
    private static int Xspacing = 50;
    private static string color = "#6cafdb";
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

        return $"{{\"key\":{node.Id}, \"name\":\"{nodeText}\", \"loc\":\"{x} {y * Yspacing}\"," +
               $"\"bottomArray\":[ {{\"portColor\":\"{color}\", \"portId\":\"1\", \"portText\":\"{node.GetType().Name} Node\"}} ]," +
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
                    $"{{\"portColor\":\"{color}\", \"portId\":\"{answer.Id}\", \"portText\":\"{answer.GetText()}\"}}";
                firstAnswer = false;
            }
            else
            {
                answerNodes +=
                    $", {{\"portColor\":\"{color}\", \"portId\":\"{answer.Id}\", \"portText\":\"{answer.GetText()}\"}}";
            }

            if (answer.NextNodeId != null)
            {
                AddLink(node.Id, (int)answer.NextNodeId, answer.Id.ToString());
            }
        }

        string questionText = $"{{\"key\":{node.Id}, \"name\":\"{node.GetQuestionText()}\", " +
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

    HashSet<int> visitedNodes = new HashSet<int>();

    public void SaveFlow(int id, string json,string flowTitle)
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
                if (!flowNodes.Any(n => Equals(n.Id, node.GetProperty("key").GetInt32())))
                {
                    SaveFlowNode(node, false);
                }
            }

            foreach (JsonElement node in nodeDataArray)
            {
                int nodeId = node.GetProperty("key").GetInt32();
                string category = node.GetProperty("category").GetString();
                Console.WriteLine($"Node ID: {nodeId}, Category: {category}");

                JsonElement[] links = linkDataArray.Where(l => l.GetProperty("from").GetInt32() == nodeId)
                    .ToArray();


                foreach (JsonElement link in links)
                {
                    string fromPort = "empty";

                    fromPort = link.GetProperty("fromPort").GetString();


                    int to = 0;

                    to = link.GetProperty("to").GetInt32();


                    Console.WriteLine($"  Link from port {fromPort} to node {to}");
                }
            }

            int[] FindNextNodeIds(int arrayId)
            {
                JsonElement[] links =
                    linkDataArray.Where(l =>
                            Equals(l.GetProperty("from").GetInt32(),
                                nodeDataArray[arrayId].GetProperty("key").GetInt32()))
                        .ToArray();
                return links.Select(l => l.GetProperty("to").GetInt32()).ToArray();
            }

            foreach (JsonElement nodeElement in nodeDataArray)
            {
                FlowNode node = flowNodes.Find(n => n.Id == nodeElement.GetProperty("key").GetInt32());
                if (node != null)
                {
                    JsonElement[] links = linkDataArray.Where(l => l.GetProperty("from").GetInt32() == node.Id)
                        .ToArray();
                    switch (node)
                    {
                        case Question question:
                            var answernodes = question.GetAnswerNodes().ToList();
                            int i = 0;
                            foreach (JsonElement link in links)
                            {
                                int to = link.GetProperty("to").GetInt32();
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


            FlowNode SaveFlowNode(JsonElement node, bool updateNextNodeId = true)
            {
                int nodeId = node.GetProperty("key").GetInt32();
                string category = node.GetProperty("category").GetString();

                // If the node has already been visited, return the visited node if updateNextNodeId is true
                if (visitedNodes.Contains(nodeId))
                {
                    return updateNextNodeId ? flowNodes.Find(n => Equals(n.Id, nodeId)) : null;
                }

                // Mark the node as visited
                visitedNodes.Add(nodeId);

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

                return newNode;
            }

            Console.WriteLine("Amount of flownodes after adding: " + flowNodes.Count);
            foreach (var flownode in flowNodes)
            {
                switch (flownode)
                {
                    case Question questionNode:
                        Console.WriteLine("Question node: " + questionNode.GetQuestionText());
                        foreach (var answer in questionNode.GetAnswerNodes())
                        {
                            Console.WriteLine("Answer: " + answer.GetText());
                            Console.WriteLine("NextNodeId: " + answer.NextNodeId);
                        }

                        break;
                    case Information informationNode:
                        Console.WriteLine("information node: " + informationNode.GetText() + " nextnodeid: " +
                                          informationNode.NextNodeId);

                        break;
                }
            }

            Console.WriteLine("Saving flownodes to database");
            _repo.SetFlowNodes(id, flowNodes);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e);
        }

        Console.WriteLine("Finished (Json -> Flow) parsing");
    }
}