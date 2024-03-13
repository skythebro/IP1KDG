using Domain.Flows.FlowComponents;

namespace Domain.Flows;

public class Participation
{
    private Dictionary<Question,Answer> answers { get; set; }
    private DateTime timeStarted { get; set; }
    private DateTime timeStopped { get; set; }
}