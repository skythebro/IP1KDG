namespace Phygital.Domain.Flows.FlowComponents;

public class AnswerOption
{
    public int Id { get; set; }
    public string Text { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; }

    public int? NextNodeId { get; set; }
    public FlowNode NextNode { get; set; }

    public AnswerOption(string text, FlowNode nextNode)
    {
        SetText(text);
        NextNode = nextNode;
    }

    public AnswerOption(string text)
    {
        SetText(text);
    }

    public AnswerOption()
    {
    }

    public string GetText() => Text;

    public void SetText(string newText)
    {
        Text = newText;
    }

    public FlowNode GetNextNode() => NextNode;

    public void SetNextNode(FlowNode nextNode)
    {
        NextNode = nextNode;
    }
}