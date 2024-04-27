using Phygital.Domain.Users;

namespace Phygital.Domain.Flows.FlowComponents;

public class Note
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime Time { get; set; }
    public int FlowNodeId { get; set; }
    public FlowNode FlowNode { get; set; }
    public string GuideId { get; set; }
    public Guide Guide { get; set; }
    
    public Note()
    {
    }

    public Note(string text, DateTime time)
    {
        Text = text;
        Time = time;
    }
    
    public string GetText()
    {
        return Text;
    }
    
    public DateTime GetTime()
    {
        return Time;
    }
    
    public void SetText(string text)
    {
        Text = text;
    }
    
    public void SetTime(DateTime time)
    {
        Time = time;
    }
    
    public void SetConnectedFlowNode(FlowNode flowNode)
    {
        FlowNode = flowNode;
    }
    
    public FlowNode GetConnectedFlowNode()
    {
        return FlowNode;
    }
    
    public void SetGuide(Guide guide)
    {
        this.Guide = guide;
    }
    
    public Guide GetGuide()
    {
        return Guide;
    }

    
    
    
}