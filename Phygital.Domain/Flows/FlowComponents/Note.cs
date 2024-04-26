using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Users;

namespace Phygital.Domain.Flows.FlowComponents;

public class Note
{
    [Key]
    public int _id { get; set; }
    public string _text { get; set; }
    public DateTime _time { get; set; }
    public FlowNode _flowNode { get; set; }
    public int flowNodeId { get; set; }
    
    public Guide guide { get; set; }
    
    public string guideId { get; set; }
    
    public Note()
    {
    }

    public Note(string text, DateTime time)
    {
        _text = text;
        _time = time;
    }
    
    public string GetText()
    {
        return _text;
    }
    
    public DateTime GetTime()
    {
        return _time;
    }
    
    public void SetText(string text)
    {
        _text = text;
    }
    
    public void SetTime(DateTime time)
    {
        _time = time;
    }
    
    public void SetConnectedFlowNode(FlowNode flowNode)
    {
        _flowNode = flowNode;
    }
    
    public FlowNode GetConnectedFlowNode()
    {
        return _flowNode;
    }
    
    public void SetGuide(Guide guide)
    {
        this.guide = guide;
    }
    
    public Guide GetGuide()
    {
        return guide;
    }

    
    
    
}