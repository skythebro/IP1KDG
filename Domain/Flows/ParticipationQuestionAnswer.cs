using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class ParticipationQuestionAnswer
{
    public int _id { get; set; }
    public int ParticipationId { get; set; }
    public int QuestionId { get; set; }
    public int AnswerOptionId { get; set; }
    
    public Participation Participation { get; set; }
    public Question Question { get; set; }
    public AnswerOption? AnswerOption { get; set; }
    
    public ParticipationQuestionAnswer()
    {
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
    
    public AnswerOption GetAnswerOption => AnswerOption;
    
    public void SetAnswerOption(AnswerOption answerOption)
    {
        AnswerOption = answerOption;
    }
    
}