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
    public ICollection<Answer>? _answerNodes { get; set; }
    public int? NextNodeId { get; set; }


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

    public Question(ICollection<Answer> answerNodes)
    {
        SetQuestionType(QuestionType.Open);
        SetQuestionText("Unknown Question");
        _answerNodes = answerNodes;
    }

    public Question(bool active, QuestionType type, string question, ICollection<Answer>? answerNodes)
    {
        _active = active;
        _answerNodes = answerNodes;
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public Question()
    {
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


    public ICollection<Answer>? GetAnswerNodes()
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