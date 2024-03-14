using System;
using System.Collections.Generic;
using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    private Dictionary<Question, List<Answer>> _answers { get; set; } // edited to allow multiple answers per user per question otherwise multiple choice isn't really possible?
    private DateTime _timeStarted { get; set; }
    private DateTime _timeStopped { get; set; } //ToDo Get the end of the flow so that you can add the _timestopped to it.
    
    public Participation()
    {
        _answers = new Dictionary<Question, List<Answer>>();
        _timeStarted = DateTime.Now;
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
    
    public DateTime StopParticipation() => _timeStopped = DateTime.Now;
}