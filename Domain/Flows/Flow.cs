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
    private readonly IFlowNode _startNode; // Start node is readonly for now will prob need to be able to be edited.
    private IFlowNode _currentNode;

    private List<Participation> _participants = new List<Participation>();

    protected Flow(string name, string description, string createdBy)
    {
        _name = name;
        _description = description;
        _createdBy = createdBy;
        _createdOn = DateTime.Now;
        _status = StatusType.Draft;
        _paused = false;
        //_startNode = new Title("Start");
        // needs to be checked I'm not sure on how to get the current node from IFlowNode, so for now ill have a startnode and the currentnode the flow is on, so that I can get the current nodes answers and return it to participation
        _startNode = GetStartNode();
        _currentNode = _startNode;
    }


    public string GetName() => _name;

    public string GetDescription() => _description;

    public string GetCreatedBy() => _createdBy;

    public DateTime GetCreatedOn() => _createdOn;

    public StatusType GetStatus() => _status;

    public bool GetPaused() => _paused;

    public IFlowNode GetStartNode()
    {
        return _startNode;
    }

    private IFlowNode GetCurrentNode()
    {
        return _currentNode;
    }

    private void MoveToNextNode(IFlowNode nextNode)
    {
        _currentNode._active = false;
        _currentNode = nextNode;
        _currentNode._active = true;
    }

    // creates a new flow node based on the type of node
    public IFlowNode CreateFlowNode(Flownode nodeType)
    {
        IFlowNode newNode;
        switch (nodeType)
        {
            case Flownode.Question:
                newNode = new Question();
                break;
            case Flownode.Note:
                newNode = new Note();
                break;
            case Flownode.Information:
                newNode = new Information();
                break;
            case Flownode.Title:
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
        IFlowNode currentNode = GetCurrentNode();

        if (currentNode is Question questionNode)
        {
            // Retrieve everyone's answers to the current question
            List<Answer> allAnswers = new List<Answer>();
            foreach (Participation participant in _participants)
            {
                // Check if the participant has answered the current question
                if (participant.GetAnswers().TryGetValue(questionNode, out var participantAnswers))
                {
                    allAnswers.AddRange(participantAnswers);
                }
            }

            // Perform majority selection on allAnswers
            Answer majorityAnswer = GetMajorityAnswer(allAnswers);

            // Get the next node based on the majority answer
            if (questionNode.GetAnswerNodes().TryGetValue(majorityAnswer, out var flowNode))
            {
                MoveToNextNode(flowNode);
            }
            else
            {
                throw new InvalidOperationException("Next node not found for the majority-selected answer.");
            }
        }
        else
        {
            // Handle other node types here?
            throw new InvalidOperationException("Unsupported node type.");
        }
    }

    private Answer GetMajorityAnswer(List<Answer> answers)
    {
        // Count occurrences of each answer
        Dictionary<Answer, int> answerCounts = new Dictionary<Answer, int>();
        foreach (Answer answer in answers)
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
        List<Answer> maxCountAnswers = answerCounts.Where(kv => kv.Value == maxCount).Select(kv => kv.Key).ToList();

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