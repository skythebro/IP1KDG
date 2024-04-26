using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

public abstract class Flow
{
    [Key]
    public int _id { get; set; }
    public string _name { get; set; }
    public string _description { get; set; }
    public string _createdBy { get; set; }
    public DateTime _createdOn { get; set; }
    public StatusType _status { get; set; }
    public bool _paused { get; set; }

    private List<Participation> _participants = new();

    public List<Participation> Participants
    {
        get { return _participants; }
        set { _participants = value; }
    }

    private List<FlowNode> _flowNodes = new();
    public List<FlowNode> FlowNodes
    {
        get { return _flowNodes; }
        set { _flowNodes = value; }
    }

    protected Flow(string name, string description, string createdBy)
    {
        _name = name;
        _description = description;
        _createdBy = createdBy;
        _createdOn = DateTime.Now;
        _status = StatusType.Draft;
        _paused = false;
    }

    public List<FlowNode> GetFlowNodes() => _flowNodes;
    
    public void AddFlowNode(FlowNode flowNode)
    {
        _flowNodes.Add(flowNode);
        _flowNodes = _flowNodes.OrderBy(e => e.Order).ToList();
    }
    
    public void RemoveFlowNode(FlowNode flowNode)
    {
        _flowNodes.Remove(flowNode);

    }

    public string GetName() => _name;

    public string GetDescription() => _description;

    public string GetCreatedBy() => _createdBy;

    public DateTime GetCreatedOn() => _createdOn;

    public StatusType GetStatus() => _status;

    public bool IsPaused() => _paused;
    
    public void TogglePaused() => _paused = !_paused;
    
    private FlowNode GetCurrentNode()
    { 
        FlowNode flow = CreateFlowNode(NodeTypes.Title);
    
        if (_flowNodes.Count == 0)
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
        _name = newName;
    }

    public void SetDescription(string newDescription)
    {
        _description = newDescription;
    }

    public void AddParticipant(Participation participant)
    {
        _participants.Add(participant);
    }

    //this method gets the next node based on all participants answers to the current question
    public void GetAndMoveToNextNodeForSelectedAnswer()
    {
        FlowNode currentNode = GetCurrentNode();

        if (currentNode is Question questionNode)
        {
            // Retrieve everyone's answers to the current question
            List<AnswerOption> allAnswers = new List<AnswerOption>();
            foreach (Participation participant in _participants)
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
        _status = newStatus;
    }
    
    public void SetCreatedBy(string newCreatedBy)
    {
        _createdBy = newCreatedBy;
    }

    public void SetCreatedOn(DateTime newCreatedOn)
    {
        _createdOn = newCreatedOn;
    }

    public void SetParticipants(List<Participation> newParticipants)
    {
        _participants = newParticipants;
    }
    
    public void SetFlowNodes(List<FlowNode> newFlowNodes)
    {
        _flowNodes = newFlowNodes;
    }
    
    public List<Participation> GetParticipants() => _participants;
}