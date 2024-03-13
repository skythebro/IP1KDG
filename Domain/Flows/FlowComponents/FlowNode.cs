namespace Domain.Flows.FlowComponents;

public interface FlowNode
{
    //TODO: Check if change is needed in Domain Model (FlowNode became Interface)
    bool _active { get; set; }
}