namespace Phygital.Domain.Flows.FlowComponents;

public class Information : FlowNode
{
    public string Text { get; set; }
    public new bool Active { get; set; }
    public int? NextNodeId { get; set; }
    public FlowNode NextNode { get; set; }
    
    public new int Order { get; set; }


    public Information(string text)
    {
        SetText(text);
    }
    
    public Information()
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
    
    public bool IsActive() => Active;
    
    public void ToggleActivation()
    {
        Active = !Active;
    }
}