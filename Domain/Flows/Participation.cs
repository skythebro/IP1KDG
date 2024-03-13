using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    private Dictionary<Question,Answer> answers { get; set; }
    private DateTime _timeStarted { get; set; }
    private DateTime _timeStopped { get; set; }
}