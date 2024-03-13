namespace Domain.Flows;

public abstract class Flow
{
    private string _name { get; set; }
    private string _description { get; set; }
    private string _createdBy { get; set; }
    private DateTime _createdOn { get; set; }
    private StatusType _status { get; set; }
    private bool _paused { get; set; }
}