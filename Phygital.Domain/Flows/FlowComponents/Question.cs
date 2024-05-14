namespace Phygital.Domain.Flows.FlowComponents;

public class Question : FlowNode
{
    public new bool Active { get; set; }
    public QuestionType Type { get; set; }
    public string QuestionName { get; set; }
    public ICollection<AnswerOption> AnswerNodes { get; set; }

    public Question(QuestionType type, string question)
    {
        SetQuestionType(type);
        SetQuestionText(question);
        AnswerNodes = new List<AnswerOption>();
    }

    public Question(QuestionType type)
    {
        SetQuestionType(type);
        SetQuestionText("Unknown Question");
        AnswerNodes = new List<AnswerOption>();
    }

    public Question(ICollection<AnswerOption> answerNodes)
    {
        SetQuestionType(QuestionType.Open);
        SetQuestionText("Unknown Question");
        AnswerNodes = answerNodes;
    }

    public Question(bool active, QuestionType type, string question, ICollection<AnswerOption> answerNodes)
    {
        Active = active;
        AnswerNodes = answerNodes;
        SetQuestionType(type);
        SetQuestionText(question);
    }

    public Question()
    {
    }
    
    public bool IsActive() => Active;
    
    public void ToggleActivation()
    {
        Active = !Active;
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

        if (AnswerNodes.Contains(answerOption))
        {
            throw new ArgumentException("AnswerOption already exists for this question.");
        }

        AnswerNodes.Add(answerOption);
    }


    public ICollection<AnswerOption> GetAnswerNodes()
    {
        return AnswerNodes;
    }

    public QuestionType GetQuestionType() => Type;

    public void SetQuestionType(QuestionType newType)
    {
        Type = newType;
    }

    public string GetQuestionText() => QuestionName;

    public void SetQuestionText(string newQuestion)
    {
        if (string.IsNullOrWhiteSpace(newQuestion))
        {
            throw new ArgumentException("Question text cannot be null or empty.");
        }

        QuestionName = newQuestion;
    }
}