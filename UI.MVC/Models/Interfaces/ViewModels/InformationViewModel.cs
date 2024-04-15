using Domain.Flows.FlowComponents;

namespace UI.MVC.Models.Interfaces.ViewModels;

public class InformationViewModel : IFlowViewModel
{
    public Information Information { get; }
    public string Title { get; }
    public int? NextNodeId { get; }

    public InformationViewModel(Information information, string title, int? nextNodeId)
    {
        Information = information;
        Title = title;
        NextNodeId = nextNodeId;
    }
}