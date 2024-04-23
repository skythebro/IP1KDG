using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Projects;

namespace DAL;

public interface IFlowNodeRepository
{
    #region SubTheme
    
    public SubTheme ReadSubTheme(int id);
    public IEnumerable<SubTheme> ReadAllSubThemes();
    public void CreateSubTheme(SubTheme subTheme);
    public void UpdateSubTheme(SubTheme subTheme);
    public void RemoveSubTheme(SubTheme subTheme);

    #endregion
    
    #region Flow
    
    public Flow ReadFlow(int id);
    public IEnumerable<Flow> ReadAllFlows();
    public void CreateFlow(Flow flow);
    public void UpdateFlow(Flow flow);

    #endregion
    
    #region IFlowNode
    
    public FlowNode ReadFlowNode(int id);
    public IEnumerable<FlowNode> ReadAllFlowNodes();
    public void CreateFlowNode(FlowNode flowNode);
    public void UpdateFlowNode(FlowNode flowNode);

    #endregion
    
    #region answerOption
    
    public AnswerOption ReadAnswerOption(int id);
    
    public IEnumerable<AnswerOption> ReadAllAnswerOptions();
    public void CreateAnswerOption(AnswerOption answerOption);
    public void UpdateAnswerOption(AnswerOption answerOption);
    
    #endregion
   
    #region Note
    
    public Note ReadNote(int id);
    public IEnumerable<Note> ReadAllNotes();
    public void CreateNote(Note note);
    public void UpdateNote(Note note);
    
    #endregion
    
    #region Question
    
    public Question ReadQuestion(int id);
    public IEnumerable<Question> ReadAllQuestions();
    public void CreateQuestion(Question question);
    public void UpdateQuestion(Question question);
    
    #endregion
    
    #region Information
    
    public Information ReadInformation(int id);

    public IEnumerable<Information> ReadAllInformation();

    public void CreateInformation(Information information);

    public void UpdateInformation(Information information);
    
    #endregion
    
    #region Participation
    
    public Participation ReadParticipation(int id);

    public IEnumerable<Participation> ReadAllParticipations();

    public void CreateParticipation(Participation participation);

    public void UpdateParticipation(Participation participation);
    
    #endregion
    
    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id);
    public IEnumerable<ParticipationQuestionAnswer> ReadAllParticipationQuestionAnswers();

    public void CreateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    public void UpdateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    #endregion
    
    #region ParticipationQuestionAnswerOption

    public ParticipationQuestionAnswerOption ReadParticipationQuestionAnswerOption(int id);
    public IEnumerable<ParticipationQuestionAnswerOption> ReadAllParticipationQuestionAnswerOptions();

    public void CreateParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    public void UpdateParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    #endregion
    
    
}