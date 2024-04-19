using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;
[Serializable]
public abstract class FlowNode
{
    [Key]
    public int _id { get; set; }
    
    //TODO: Check if change is needed in Domain Model (IFlowNode became Interface)
    public bool _active { get; set; }
    
    public int Order { get; set; }
    
    public bool FirstNode { get; set; }
    
    public int FlowId { get; set; }
    
    public Flow Flow { get; set; }

    protected FlowNode()
    {
    }
    
}