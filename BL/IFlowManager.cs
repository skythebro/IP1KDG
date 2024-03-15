using Domain.Flows.FlowComponents;

namespace BL;

public interface IFlowManager
{
    Information AddInformation(String information);
    public Question AddQuestion(bool active, QuestionType questionType, String text);
}