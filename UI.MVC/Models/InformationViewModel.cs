using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

public class InformationViewModel(Information information, string title, int? nextnodeid)
{
    public Information Information = information;
    public string Title = title;
    public int? Nextnodeid = nextnodeid;
}