using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

public class ParticipationQuestionAnswer
{
    [Key]
    public int _id { get; set; }
    public int ParticipationId { get; set; }
    public int QuestionId { get; set; }
    
    public Participation Participation { get; set; }
    public Question Question { get; set; }
    [NotMapped]
    public IEnumerable<ParticipationQuestionAnswerOption> ParticipationQuestionAnswerOptions { get; set; }
    
    public String OpenQuestionAnswer { get; set; }
    
    public ParticipationQuestionAnswer()
    {
        ParticipationQuestionAnswerOptions = new List<ParticipationQuestionAnswerOption>();
    }
    
    public Participation GetParticipation => Participation;
    
    public void SetParticipation(Participation participation)
    {
        Participation = participation;
    }
    
    public Question GetQuestion => Question;
    
    public void SetQuestion(Question question)
    {
        Question = question;
    }
    
    public IEnumerable<ParticipationQuestionAnswerOption> GetAnswerOptions => ParticipationQuestionAnswerOptions;
    
    public void SetAnswerOptions(List<ParticipationQuestionAnswerOption> answerOptions)
    {
        ParticipationQuestionAnswerOptions = answerOptions;
    }
    
    public void AddAnswerOption(ParticipationQuestionAnswerOption answerOption)
    {
        List<ParticipationQuestionAnswerOption> answerOptionsList = ParticipationQuestionAnswerOptions.ToList();
        answerOptionsList.Add(answerOption);
        ParticipationQuestionAnswerOptions = answerOptionsList;
    }
    
    public String GetOpenQuestionAnswer => OpenQuestionAnswer;
    
    public void SetOpenQuestionAnswer(String openQuestionAnswer)
    {
        OpenQuestionAnswer = openQuestionAnswer;
    }
}