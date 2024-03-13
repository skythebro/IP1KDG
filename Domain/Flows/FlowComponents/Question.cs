namespace Domain.Flows.FlowComponents;

public class Question : FlowNode
{
    public bool _active { get; set; }
    private QuestionType _type { get; set; }
    private string _question { get; set; }
    private Dictionary<Answer,FlowNode> _answerNodes { get; set; }
}