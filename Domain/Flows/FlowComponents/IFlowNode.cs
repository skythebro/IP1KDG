using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public interface IFlowNode
{
    [Key]
    public int Id { get; set; }
    bool _active { get; set; }
    
}