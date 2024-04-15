using System;
using System.Collections.Generic;
using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    private Dictionary<Question, List<AnswerOption>> _answers { get; set; } // edited to allow multiple answers per user per question otherwise multiple choice isn't really possible?
    private DateTime _timeStarted { get; set; }
    private DateTime _timeStopped { get; set; } 
    
    public Participation()
    {
        _answers = new Dictionary<Question, List<AnswerOption>>();
        _timeStarted = DateTime.Now;
    }
    //this will handle single choice and multiple choice questions well may need to be changed for range and open questions
    public void AddAnswer(Question question, AnswerOption answerOption)
    {
        if (!_answers.ContainsKey(question))
        {
            _answers[question] = new List<AnswerOption>();
        }
        _answers[question].Add(answerOption);
    }
    public Dictionary<Question, List<AnswerOption>> GetAnswers() => _answers;
    
    public DateTime StopParticipation() => _timeStopped = DateTime.Now;
}