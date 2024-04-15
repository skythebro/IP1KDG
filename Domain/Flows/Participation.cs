using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    [Key]
    public int _id { get; set; }
    public List<ParticipationQuestionAnswer> _participationQuestionAnswers { get; set; }
    public DateTime _timeStarted { get; set; }
    public DateTime _timeStopped { get; set; } 
    
    public Participation()
    {
        _participationQuestionAnswers = new List<ParticipationQuestionAnswer>();
        _timeStarted = DateTime.Now;
    }
    public List<ParticipationQuestionAnswer> GetAnswers() => _participationQuestionAnswers;
    
    public DateTime StopParticipation() => _timeStopped = DateTime.Now;
    
    public void AddParticipationQuestionAnswer (ParticipationQuestionAnswer participationQuestionAnswer) => _participationQuestionAnswers.Add(participationQuestionAnswer);
}