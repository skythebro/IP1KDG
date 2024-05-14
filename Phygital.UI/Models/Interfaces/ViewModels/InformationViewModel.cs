using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models.Interfaces.ViewModels;

public class InformationViewModel : IFlowViewModel
{
    public Information Information { get; }
    public string Title { get; }
    public List<Participation> Participation { get; }

    public InformationViewModel(Information information, string title, List<Participation> participation)
    {
        Information = information;
        Title = title;
        Participation = participation;
    }
}