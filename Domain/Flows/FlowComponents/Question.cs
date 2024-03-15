using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public class Question : IFlowNode
{
    public int Id { get; set; }
    public bool _active { get; set; }
    private QuestionType _type { get; set; }
    private string? _question { get; set; }
    private Dictionary<Answer,IFlowNode> _answerNodes { get; set; } // If we make IFlowNode nullable in the dictionary,
                                                                    // then the organization can add the next node later on?
                                                                    // This makes initial creation of an answer easier because it doesnt need a next IFlowNode to be there when adding an answer?
    
    public Question(QuestionType type, string question)
    {
        SetQuestionType(type);
        SetQuestionText(question);
        _answerNodes = new Dictionary<Answer, IFlowNode>();
    }
    
    public Question()
    {
        SetQuestionType(QuestionType.Open);
        SetQuestionText("Unknown Question");
        _answerNodes = new Dictionary<Answer, IFlowNode>();
    }

    public Question(bool active, QuestionType type, string question)
    {
        _active = active;
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public void AddAnswer(Answer answer, IFlowNode nextNode)
    {
        if (answer == null)
        {
            throw new ArgumentNullException(nameof(answer), "Answer cannot be null.");
        }
        
        if (nextNode == null)
        {
            throw new ArgumentNullException(nameof(nextNode), "Next node cannot be null.");
        }
        if (_answerNodes.ContainsKey(answer))
        {
            throw new ArgumentException("Answer already exists for this question.");
        }

        _answerNodes.Add(answer, nextNode);
    }
    
    public Dictionary<Answer, IFlowNode> GetAnswerNodes()
    {
        return _answerNodes;
    }
    public QuestionType GetQuestionType() => _type;
    
    public void SetQuestionType(QuestionType newType)
    {
        _type = newType;
    }
    
    public string GetQuestionText() => _question;
    
    public void SetQuestionText(string newQuestion)
    {
        if (string.IsNullOrWhiteSpace(newQuestion))
        {
            throw new ArgumentException("Question text cannot be null or empty.");
        }
        _question = newQuestion;
    }
    
    
    
}