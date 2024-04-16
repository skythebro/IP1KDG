using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models.Interfaces.ViewModels;

public class InformationViewModel : IFlowViewModel
{
    public Information Information { get; }
    public string Title { get; }
    public Participation Participation { get; } //todo: change to list of participants

    public InformationViewModel(Information information, string title, Participation participation)
    {
        Information = information;
        Title = title;
        Participation = participation;
    }
}