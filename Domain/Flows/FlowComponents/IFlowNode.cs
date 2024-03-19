using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public interface IFlowNode
{
    [Key]
    public int _id { get; set; }
    
    //TODO: Check if change is needed in Domain Model (IFlowNode became Interface)
    bool _active { get; set; }
    
}