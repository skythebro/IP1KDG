using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models.Interfaces.ViewModels;

public class InformationViewModel : IFlowViewModel
{
    public Information Information { get; }
    [Required]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "De titel moet langer dan 3 tekens zijn en kleiner dan 30 tekens")]
    public string Title { get; }
    public List<Participation> Participation { get; }

    public InformationViewModel(Information information, string title, List<Participation> participation)
    {
        Information = information;
        Title = title;
        Participation = participation;
    }
}