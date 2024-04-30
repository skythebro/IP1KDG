using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Flows;

public abstract class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public StatusType Status { get; set; }
    public bool Paused { get; set; }
    public List<Participation> Participants = new();

    public List<FlowNode> FlowNodes = new();

    protected Flow(string name, string description, string createdBy)
    {
        Name = name;
        Description = description;
        CreatedBy = createdBy;
        CreatedOn = DateTime.Now;
        Status = StatusType.Draft;
        Paused = false;
    }

    public List<FlowNode> GetFlowNodes() => FlowNodes;
    
    public void AddFlowNode(FlowNode flowNode)
    {
        FlowNodes.Add(flowNode);
        FlowNodes = FlowNodes.OrderBy(e => e.Order).ToList();
    }
    
    public void RemoveFlowNode(FlowNode flowNode)
    {
        FlowNodes.Remove(flowNode);

    }

    public string GetName() => Name;

    public string GetDescription() => Description;

    public string GetCreatedBy() => CreatedBy;

    public DateTime GetCreatedOn() => CreatedOn;

    public StatusType GetStatus() => Status;

    public bool IsPaused() => Paused;
    
    public void TogglePaused() => Paused = !Paused;
    
    private FlowNode GetCurrentNode()
    { 
        FlowNode flow = CreateFlowNode(NodeTypes.Title);
    
        if (FlowNodes.Count == 0)
        {
            flow.FirstNode = true;
        }
    
        return flow;
    }

    // creates a new flow node based on the type of node
    public static FlowNode CreateFlowNode(NodeTypes nodeType)
    {
        FlowNode newNode;
        switch (nodeType)
        {
            case NodeTypes.Question:
                newNode = new Question();
                break;
            case NodeTypes.Information:
                newNode = new Information();
                break;
            case NodeTypes.Title:
                newNode = new Title();
                break;
            default:
                throw new ArgumentException("Invalid flow node type.");
        }

        return newNode;
    }

    public void SetName(string newName)
    {
        Name = newName;
    }

    public void SetDescription(string newDescription)
    {
        Description = newDescription;
    }

    public void AddParticipant(Participation participant)
    {
        Participants.Add(participant);
    }

    //this method gets the next node based on all participants answers to the current question
    public void GetAndMoveToNextNodeForSelectedAnswer()
    {
        FlowNode currentNode = GetCurrentNode();

        if (currentNode is Question questionNode)
        {
            // Retrieve everyone's answers to the current question
            List<AnswerOption> allAnswers = new List<AnswerOption>();
            foreach (Participation participant in Participants)
            {
                // Check if the participant has answered the current question
                //todo: change this to use the new ParticipationQuestionAnswer table or differently if necessary
                // if (participant.GetAnswers().TryGetValue(questionNode, out var participantAnswers))
                // {
                //     allAnswers.AddRange(participantAnswers);
                // }
            }

            // Perform majority selection on allAnswers
            AnswerOption majorityAnswerOption = GetMajorityAnswer(allAnswers);
            
           // MoveToNextNode(majorityAnswerOption.GetNextNode());
        }
        else
        {
            // Handle other node types here?
            throw new InvalidOperationException("Unsupported node type.");
        }
    }

    private static AnswerOption GetMajorityAnswer(List<AnswerOption> answers)
    {
        // Count occurrences of each answer
        Dictionary<AnswerOption, int> answerCounts = new Dictionary<AnswerOption, int>();
        foreach (AnswerOption answer in answers)
        {
            if (answerCounts.TryGetValue(answer, out var count))
            {
                answerCounts[answer] = count + 1;
            }
            else
            {
                answerCounts[answer] = 1;
            }
        }

        // Find the maximum count
        int maxCount = answerCounts.Max(kv => kv.Value);

        // Get all the answers with the maximum count
        List<AnswerOption> maxCountAnswers = answerCounts.Where(kv => kv.Value == maxCount).Select(kv => kv.Key).ToList();

        // If there is a tie, randomly select one of the tied answers
        if (maxCountAnswers.Count > 1)
        {
            Random random = new Random();
            int randomIndex = random.Next(maxCountAnswers.Count);
            return maxCountAnswers[randomIndex];
        }

        // If there isn't a tie, return the answer with the maximum count
        return maxCountAnswers[0];
    }
    
    public void SetStatus(StatusType newStatus)
    {
        Status = newStatus;
    }
    
    public void SetCreatedBy(string newCreatedBy)
    {
        CreatedBy = newCreatedBy;
    }

    public void SetCreatedOn(DateTime newCreatedOn)
    {
        CreatedOn = newCreatedOn;
    }

    public void SetParticipants(List<Participation> newParticipants)
    {
        Participants = newParticipants;
    }
    
    public void SetFlowNodes(List<FlowNode> newFlowNodes)
    {
        FlowNodes = newFlowNodes;
    }
    
    public List<Participation> GetParticipants() => Participants;
}