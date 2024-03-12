namespace Domain.Flows;

public interface Flow
{
    string name { get; set; }
    string description { get; set; }

    string createdBy { get; set; }
    DateTime createdOn { get; set; }
    StatusType status { get; set; }
    bool paused { get; set; }
}