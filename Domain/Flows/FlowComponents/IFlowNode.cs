namespace Domain.Flows.FlowComponents;

public interface IFlowNode
{
    //TODO: Check if change is needed in Domain Model (IFlowNode became Interface)
    bool _active { get; set; }
    
}