using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public class Question : IFlowNode
{
    [Key]
    public int _id { get; set; }
    public bool _active { get; set; }
    private QuestionType _type { get; set; }
    private string? _question { get; set; }
    private List<Answer> _answerNodes { get; set; }
    
    public Question(QuestionType type, string question)
    {
        SetQuestionType(type);
        SetQuestionText(question);
        _answerNodes = new List<Answer>();
    }
    
    public Question(QuestionType type)
    {
        SetQuestionType(type);
        SetQuestionText("Unknown Question");
        _answerNodes = new List<Answer>();
    }
    
    public Question()
    {
        SetQuestionType(QuestionType.Open);
        SetQuestionText("Unknown Question");
        _answerNodes = new List<Answer>();
    }

    public Question(bool active, QuestionType type, string question)
    {
        _active = active;
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public void AddAnswer(Answer answer)
    {
        if (answer == null)
        {
            throw new ArgumentNullException(nameof(answer), "Answer cannot be null.");
        }
        if (_answerNodes.Contains(answer))
        {
            throw new ArgumentException("Answer already exists for this question.");
        }

        _answerNodes.Add(answer);
    }
    
    public List<Answer> GetAnswerNodes()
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