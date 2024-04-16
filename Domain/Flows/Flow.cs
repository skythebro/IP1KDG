using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public abstract class Flow
{
    private string _name { get; set; }
    private string _description { get; set; }
    private string _createdBy { get; set; }
    private DateTime _createdOn { get; set; }
    private StatusType _status { get; set; }
    private bool _paused { get; set; }
    private FlowNode? _currentNode;

    private List<Participation> _participants = new List<Participation>();

    protected Flow(string name, string description, string createdBy)
    {
        _name = name;
        _description = description;
        _createdBy = createdBy;
        _createdOn = DateTime.Now;
        _status = StatusType.Draft;
        _paused = false;
        _currentNode = GetCurrentNode();
    }


    public string GetName() => _name;

    public string GetDescription() => _description;

    public string GetCreatedBy() => _createdBy;

    public DateTime GetCreatedOn() => _createdOn;

    public StatusType GetStatus() => _status;

    public bool GetPaused() => _paused;
    
    private FlowNode GetCurrentNode()
    {
        return _currentNode ??= CreateFlowNode(NodeTypes.Title);
    }

    private void MoveToNextNode(FlowNode nextNode)
    {
        if (_currentNode == null) return;
        _currentNode._active = false;
        _currentNode = nextNode;
        _currentNode._active = true;
    }

    // creates a new flow node based on the type of node
    public FlowNode CreateFlowNode(NodeTypes nodeType)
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
            
            MoveToNextNode(majorityAnswerOption.GetNextNode());
        }
        else
        {
            // Handle other node types here?
            throw new InvalidOperationException("Unsupported node type.");
        }
    }

    private AnswerOption GetMajorityAnswer(List<AnswerOption> answers)
    {
        // Count occurrences of each answer
        Dictionary<AnswerOption, int> answerCounts = new Dictionary<AnswerOption, int>();
        foreach (AnswerOption answer in answers)
        {
            if (!answerCounts.ContainsKey(answer))
            {
                answerCounts[answer] = 1;
            }
            else
            {
                answerCounts[answer]++;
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
        return maxCountAnswers.First();
    }
}