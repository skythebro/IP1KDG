using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Domain.Flows.FlowComponents;

public class Question : FlowNode
{
    public bool _active { get; set; }
    public QuestionType _type { get; set; }
    public string? _question { get; set; }
    public ICollection<AnswerOption>? _answerNodes { get; set; }

    public Question(QuestionType type, string question)
    {
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public Question(QuestionType type)
    {
        SetQuestionType(type);
        SetQuestionText("Unknown Question");
    }

    public Question(ICollection<AnswerOption> answerNodes)
    {
        SetQuestionType(QuestionType.Open);
        SetQuestionText("Unknown Question");
        _answerNodes = answerNodes;
    }

    public Question(bool active, QuestionType type, string question, ICollection<AnswerOption>? answerNodes)
    {
        _active = active;
        _answerNodes = answerNodes;
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public Question()
    {
    }
    
    public bool IsActive() => _active;
    
    public void ToggleActivation()
    {
        _active = !_active;
    }
    
    public int GetOrder() => Order;
    
    public void SetOrder(int newOrder)
    {
        Order = newOrder;
    }

    public void AddAnswer(AnswerOption answerOption)
    {
        if (answerOption == null)
        {
            throw new ArgumentNullException(nameof(answerOption), "AnswerOption cannot be null.");
        }

        if (_answerNodes.Contains(answerOption))
        {
            throw new ArgumentException("AnswerOption already exists for this question.");
        }

        _answerNodes.Add(answerOption);
    }


    public ICollection<AnswerOption>? GetAnswerNodes()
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