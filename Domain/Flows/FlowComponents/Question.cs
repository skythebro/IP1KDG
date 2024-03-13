namespace Domain.Flows.FlowComponents;

public class Question : FlowNode
{
    public bool active { get; set; }
    private QuestionType type { get; set; }
    private string question { get; set; }
    private Dictionary<Answer,FlowNode> answerNodes { get; set; }
}