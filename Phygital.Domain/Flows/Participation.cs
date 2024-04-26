using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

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
        DateTime now = DateTime.Now;
        _timeStarted = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
    }
    public List<ParticipationQuestionAnswer> GetAnswers() => _participationQuestionAnswers;

    public void StopParticipation()
    {
        DateTime now = DateTime.Now;
        _timeStopped = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
    }
    
    public void AddParticipationQuestionAnswer (ParticipationQuestionAnswer participationQuestionAnswer) => _participationQuestionAnswers.Add(participationQuestionAnswer);
}