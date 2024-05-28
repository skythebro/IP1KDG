using Phygital.Domain.Flows.FlowComponents;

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