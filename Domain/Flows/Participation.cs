using System;
using System.Collections.Generic;
using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    private Dictionary<Question, List<Answer>> _answers { get; set; } // edited to allow multiple answers per user per question otherwise multiple choice isn't really possible?
    private DateTime _timeStarted { get; set; }
    private DateTime _timeStopped { get; set; } 
    
    public Participation()
    {
        _answers = new Dictionary<Question, List<Answer>>();
        DateTime now = DateTime.Now;
        _timeStarted = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
    }
    //this will handle single choice and multiple choice questions well may need to be changed for range and open questions
    public void AddAnswer(Question question, Answer answer)
    {
        if (!_answers.ContainsKey(question))
        {
            _answers[question] = new List<Answer>();
        }
        _answers[question].Add(answer);
    }
    public Dictionary<Question, List<Answer>> GetAnswers() => _answers;

    public void StopParticipation()
    {
        DateTime now = DateTime.Now;
        _timeStopped = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
    }
}