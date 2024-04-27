namespace Phygital.Domain.Flows.FlowComponents;
[Serializable]
public abstract class FlowNode
{
    public int Id { get; set; }
    
    public bool Active { get; set; }
    
    public int Order { get; set; }
    
    public bool FirstNode { get; set; }
    
    public int FlowId { get; set; }
    
    public Flow Flow { get; set; }

    protected FlowNode()
    {
    }
    
}