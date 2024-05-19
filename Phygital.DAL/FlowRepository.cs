using System.Linq.Expressions;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public class FlowRepository : IFlowNodeRepository
{
    private readonly FlowDbContext _dbContext;

    public FlowRepository(FlowDbContext context)
    {
        _dbContext = context;
    }

    #region Flow

    public Flow ReadFlow(int id)
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.Participants).SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<Flow> ReadAllFlows()
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).Include(f => f.Participants);
    }

    public void CreateFlow(Flow flow)
    {
        _dbContext.FlowDb.Add(flow);
        _dbContext.SaveChanges();
    }

    public void UpdateFlow(Flow flow)
    {
        _dbContext.FlowDb.Update(flow);
        _dbContext.SaveChanges();
    }

    public void SetFlowNodes(int flowId, ICollection<FlowNode> flowNodes)
    {
        // var subTheme = _dbContext.SubThemeDb
        //     .FirstOrDefault(st => st.subThemeFlows.Any(f => f.Id == flowId));
        //
        var currentFlow = _dbContext.FlowDb.AsNoTracking()
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == flowId);

        Flow updatedFlow = currentFlow;
        updatedFlow.FlowNodes = flowNodes.ToList();

        // Flow updatedFlow;
        // if (currentFlow is LinearFlow)
        // {
        //     updatedFlow = new LinearFlow(currentFlow.Name, currentFlow.Description, currentFlow.CreatedBy);
        // }
        // else
        // {
        //     updatedFlow = new CircularFlow(currentFlow.Name, currentFlow.Description, currentFlow.CreatedBy);
        // }
        //
        // foreach (var nodes in flowNodes.ToList())
        // {
        //     switch (nodes)
        //     {
        //         case Title titleNode:
        //             Title title = new Title
        //             {
        //                 Text = titleNode.Text,
        //                 Id = titleNode.Id,
        //                 NextNodeId = titleNode.NextNodeId
        //             };
        //             flowNodes.Remove(titleNode);
        //             flowNodes.Add(title);
        //             break;
        //         case Information informationNode:
        //             Information information = new Information
        //             {
        //                 Text = informationNode.Text,
        //                 NextNodeId = informationNode.NextNodeId,
        //                 Id = informationNode.Id
        //             };
        //             flowNodes.Remove(informationNode);
        //             flowNodes.Add(information);
        //             break;
        //         case Question questionNode:
        //             List<AnswerOption> newAnswerOptions = new List<AnswerOption>();
        //             if (questionNode.AnswerNodes.Count != 0)
        //             {
        //                 foreach (var answerOption in questionNode.AnswerNodes)
        //                 {
        //                     AnswerOption option = new AnswerOption
        //                     {
        //                         Text = answerOption.Text,
        //                         NextNodeId = answerOption.NextNodeId,
        //                         QuestionId = answerOption.QuestionId,
        //                         Id = answerOption.Id
        //                     };
        //                     newAnswerOptions.Add(option);
        //                 }
        //             }
        //
        //             Question question = new Question
        //             {
        //                 QuestionName = questionNode.QuestionName,
        //                 Id = questionNode.Id,
        //                 Type = questionNode.Type,
        //             };
        //             question.AnswerNodes = newAnswerOptions;
        //             flowNodes.Remove(questionNode);
        //             flowNodes.Add(question);
        //             break;
        //     }
        // }
        //
        // updatedFlow.Id = 0;
        // updatedFlow.FlowNodes = flowNodes.ToList();
        // // add the new flow to the subtheme of the original flow
        //
        // subTheme.AddFlow(updatedFlow);
        // _dbContext.SaveChanges();
        // PrintTrackedEntities();
        // _dbContext.ChangeTracker.Clear();
        // updatedFlow = _dbContext.FlowDb
        //     .Include(f => f.FlowNodes)
        //     .ThenInclude(fn => (fn as Question).AnswerNodes)
        //     .Include(f => f.FlowNodes)
        //     .ThenInclude(fn => (fn as Information).NextNode)
        //     .SingleOrDefault(f => f.Id == updatedFlow.Id);
        UpdateFlowChanges(updatedFlow, flowId);
    }

    public void UpdateFlowChanges(Flow updatedFlow, int originalFlowId)
    {
        // Dictionaries to store old to new ID mappings
        Dictionary<int, int> idMapQuestion = new Dictionary<int, int>();
        Dictionary<int, int> idMapInfo = new Dictionary<int, int>();
        Dictionary<int, int> idAnswerOption = new Dictionary<int, int>();

        // Step 1: Store old IDs and reset IDs for the new flow nodes
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    var oldQuestionId = questionNode.Id;
                    idMapQuestion[oldQuestionId] = 0; // Temporarily store old ID with placeholder for new ID
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        idAnswerOption[answerOption.Id] = 0; // Placeholder for new ID
                    }

                    break;
                case Information informationNode:
                    var oldInfoId = informationNode.Id;
                    idMapInfo[oldInfoId] = 0; // Placeholder for new ID
                    break;
            }

            node.Id = 0; // Reset the ID to force generating a new ID
        }

        // Load the existing Flow from the database using the originalFlowId
        var existingFlow = _dbContext.FlowDb
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == originalFlowId);

        // Check if the existing Flow is null
        if (existingFlow == null)
        {
            Console.WriteLine("Existing flow is null");
            return;
        }

        // Remove the existing Flow from the DbContext
        _dbContext.FlowDb.Remove(existingFlow);
        _dbContext.SaveChanges();

        // Step 2: Add the updated Flow to the database to generate new IDs
        _dbContext.FlowDb.Add(updatedFlow);
        _dbContext.SaveChanges();

        // Step 3: Map old IDs to new IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    var oldQuestionId = idMapQuestion.FirstOrDefault(x => x.Value == 0).Key;
                    idMapQuestion[oldQuestionId] = questionNode.Id; // Update mapping with new ID
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        var oldAnswerOptionId = idAnswerOption.FirstOrDefault(x => x.Value == 0).Key;
                        idAnswerOption[oldAnswerOptionId] = answerOption.Id; // Update mapping with new ID
                    }

                    break;
                case Information informationNode:
                    var oldInfoId = idMapInfo.FirstOrDefault(x => x.Value == 0).Key;
                    idMapInfo[oldInfoId] = informationNode.Id; // Update mapping with new ID
                    break;
            }
        }

        // Step 4: Update references in the flow nodes to use the new IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        if (answerOption.NextNodeId != null &&
                            idAnswerOption.ContainsKey(answerOption.NextNodeId.Value))
                        {
                            answerOption.NextNodeId =
                                idAnswerOption[answerOption.NextNodeId.Value]; // Update reference with new ID
                        }
                    }

                    break;
                case Information informationNode:
                    if (informationNode.NextNodeId != null && idMapInfo.TryGetValue(informationNode.NextNodeId.Value, value: out var value))
                    {
                        informationNode.NextNodeId =
                            value; // Update reference with new ID
                    }

                    break;
            }
        }

        // Save the changes to the DbContext
        _dbContext.SaveChanges();


//         // Load the existing Flow from the database using the originalFlowId
//         // Create a dictionary to map old IDs to new IDs for FlowNodes
//         Dictionary<int, int> idMap = new Dictionary<int, int>();
//
//         // Create a list to store AnswerOptions and their associated Question node's old ID and NextNodeId
//         List<(int questionOldId, AnswerOption answerOption)> answerOptionsList = new List<(int, AnswerOption)>();
//
//         List<(int questionOldId, Information info)> InformationList = new List<(int, Information)>();
//
//
//         // Set the IDs of the FlowNodes inside updatedFlow to 0 and keep track of old IDs
//         foreach (var node in updatedFlow.GetFlowNodes())
//         {
//             // Save the old ID
//             var oldId = node.Id; // Get the old ID
//             node.Id = 0; // Reset the ID
//             // If the node is a Question, reset its AnswerOptions' IDs
//
//             // If the node is a Question, remove its AnswerOptions and add them to the list
//             if (node is Question questionNode)
//             {
//                 foreach (var answerOption in questionNode.AnswerNodes)
//                 {
//                     var newansweroption = new AnswerOption
//                     {
//                         Text = answerOption.Text,
//                         NextNodeId = answerOption.NextNodeId,
//                         NextNode = answerOption.NextNode,
//                         Id = 0,
//                         Question = answerOption.Question,
//                         QuestionId = answerOption.QuestionId
//                     };
//
//                     answerOptionsList.Add((oldId, newansweroption));
//                 }
//
//                 questionNode.AnswerNodes.Clear();
//             }
//
//             if (node is Information informationNode)
//             {
//                 informationNode.Id = 0; // Reset the ID
//                 InformationList.Add((oldId, informationNode));
//             }
//             _dbContext.SaveChanges();
//             idMap[oldId] = node.Id; // Map the old ID to the new ID
//         }
//
//
//         var existingFlow = _dbContext.FlowDb
//             .Include(f => f.FlowNodes)
//             .ThenInclude(fn => (fn as Question).AnswerNodes)
//             .Include(f => f.FlowNodes)
//             .ThenInclude(fn => (fn as Information).NextNode)
//             .SingleOrDefault(f => f.Id == originalFlowId);
//
//
// // Remove the existing Flow from the DbContext
//
//
//         _dbContext.FlowDb.Remove(existingFlow);
//         
//         // Add the updated Flow to the database to generate the IDs
//         _dbContext.FlowDb.Add(updatedFlow);
//         _dbContext.SaveChanges();
//
//         // Retrieve the updated Flow from the database without tracking
//         updatedFlow = _dbContext.FlowDb
//             .Include(f => f.FlowNodes)
//             .ThenInclude(fn => (fn as Question).AnswerNodes).ThenInclude(answerOption => answerOption.NextNode)
//             .Include(f => f.FlowNodes)
//             .ThenInclude(fn => (fn as Information).NextNode)
//             .SingleOrDefault(f => f.Id == updatedFlow.Id);
//         if (updatedFlow == null)
//         {
//             Console.WriteLine("Updatedflow is null");
//             return;
//         }
//
// // Re-add the AnswerOptions to their respective Question nodes and update their NextNodeId
//         foreach (var (questionOldId, answerOption) in answerOptionsList)
//         {
//             if (idMap.ContainsKey(questionOldId))
//             {
//                 var questionNewId = idMap[questionOldId];
//                 var questionNode = updatedFlow.FlowNodes.OfType<Question>().SingleOrDefault(q => q.Id == questionNewId);
//                 if (questionNode != null)
//                 {
//                     if (answerOption.NextNodeId != null &&
//                         idMap.TryGetValue(answerOption.NextNodeId.Value, out var value))
//                     {
//                         answerOption.NextNodeId = value;
//                     }
//
//                     // Find the same Question node in updatedFlow.FlowNodes and add the AnswerOption to it
//                     var updatedQuestionNode =
//                         updatedFlow.FlowNodes.OfType<Question>().SingleOrDefault(q => q.Id == questionNode.Id);
//                     if (updatedQuestionNode != null)
//                     {
//                         updatedQuestionNode.AnswerNodes.Add(answerOption);
//                     }
//                 }
//             }
//         }
//
//         // Update the NextNodeId of AnswerNodes
//         foreach (var node in updatedFlow.FlowNodes)
//         {
//             if (node is Question questionNode)
//             {
//                 foreach (var answer in questionNode.AnswerNodes)
//                 {
//                     // If the AnswerNode does not have a NextNode, set NextNodeId to null
//                     if (answer.NextNode == null)
//                     {
//                         answer.NextNodeId = null;
//                     }
//                     // Otherwise, update the NextNodeId using the idMap
//                     else if (answer.NextNodeId != null && idMap.TryGetValue(answer.NextNodeId.Value, out var value))
//                     {
//                         answer.NextNodeId = value;
//                     }
//                 }
//             }
//             // else if (node is Information informationNode)
//             // {
//             //     // Update the NextNodeId of Information node using the idMap
//             //     if (informationNode.NextNodeId != null && idMap.TryGetValue(informationNode.NextNodeId.Value, out var value))
//             //     {
//             //         informationNode.NextNodeId = value;
//             //     }
//             // }
//         }
//
//
//         foreach (var (questionOldId, oldInformationNode) in InformationList)
//         {
//             var informationNewId = idMap[questionOldId];
//             var InformatioNode = updatedFlow.FlowNodes.OfType<Information>()
//                 .SingleOrDefault(q => q.Id == informationNewId);
//             if (InformatioNode != null)
//             {
//                 if (InformatioNode.NextNodeId != null)
//                 {
//                     InformatioNode.NextNodeId = oldInformationNode.NextNodeId;
//                 }
//                 else
//                 {
//                     InformatioNode.NextNodeId = null;
//                 }
//             }
//         }
//         
// // Save the changes to the DbContext
//         _dbContext.SaveChanges();
//
// // Update the updated Flow in the DbContext
//         _dbContext.FlowDb.Update(updatedFlow);
//
// // Save the changes to the DbContext
//         _dbContext.SaveChanges();
    }

    #endregion


    //Console.WriteLine("------------------------------------------------");
    // for testing if questions are being saved correctly
    // foreach (var node in flowNodes.ToList())
    // {
    //     switch (node)
    //     {
    //         case Question questionNode:
    //             Console.WriteLine("QuestionNodeId"+ questionNode.Id);
    //             Console.WriteLine("QuestionNodeName"+ questionNode.QuestionName);
    //             Console.WriteLine("QuestionNodeAnswernodesCount"+ questionNode.AnswerNodes.Count);
    //             foreach (var answer in questionNode.AnswerNodes)
    //             {
    //                 Console.WriteLine("AnswerNodeId"+ answer.Id);
    //                 Console.WriteLine("AnswerNodeText"+ answer.Text);
    //                 Console.WriteLine("AnswerNodeNextNodeId"+ answer.NextNodeId);
    //             }
    //             
    //             break;
    //         case Information informationNode:
    //             Console.WriteLine("informationNodeId"+ informationNode.Id);
    //             Console.WriteLine("informationNodeText"+ informationNode.Text);
    //             Console.WriteLine("informationNodeNextNodeId"+ informationNode.NextNodeId);
    //             break;
    //             
    //     }
    // }
    //Console.WriteLine("------------------------------------------------");


    #region IflowNode

    public FlowNode ReadFlowNode(int id)
    {
        return _dbContext.FlowNodeDb.SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<FlowNode> ReadAllFlowNodes()
    {
        return _dbContext.FlowNodeDb;
    }

    public void CreateFlowNode(FlowNode flowNode)
    {
        throw new NotImplementedException();
    }

    public void CreateFlowNode(Flow existingFlow, FlowNode flowNode)
    {
        int oldId = flowNode.Id;
        flowNode.Id = 0;

        int id;
        switch (flowNode.GetType().Name)
        {
            case nameof(Question):
                Question questionNode = (Question)flowNode;
                //Voeg toe aan DB
                existingFlow.FlowNodes.Add(flowNode);
                _dbContext.FlowNodeDb.Add(questionNode);
                _dbContext.FlowDb.Update(existingFlow);
                _dbContext.SaveChanges();


                //Plaats aangepast ID in de changedIDs array;

                //Verander de ga door elke answerOption
                //indien het ID overeenkomt met een ID uit de changedIDs array
                //verander het ID naar het nieuwe ID

                ;
                break;

            case nameof(Information):
                break;

            case nameof(Title):
                break;
        }
        //id = _dbContext.; //GET THE ID OF THE NEWLY ADDED NODE BY SEARCHING FOR A NODE THAT MATCHES ALL THE PROPERTIES OF THE NEWLY ADDED NODE

        _dbContext.FlowDb.Update(existingFlow);

        _dbContext.SaveChanges();
    }


    public void UpdateFlowNode(FlowNode flowNode)
    {
        _dbContext.FlowNodeDb.Update(flowNode);
        _dbContext.SaveChanges();
    }

    #endregion

    #region AnswerOption

    public AnswerOption ReadAnswerOption(int id)
    {
        return _dbContext.AnswerOptionDb.Include(e => e.NextNode).SingleOrDefault(a => a.Id == id);
    }

    public IEnumerable<AnswerOption> ReadAllAnswerOptions()
    {
        return _dbContext.AnswerOptionDb;
    }

    public void CreateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.AnswerOptionDb.Add(answerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.AnswerOptionDb.Update(answerOption);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Note

    public Note ReadNote(int id)
    {
        return _dbContext.NoteDb.Include(n => n.FlowNode).SingleOrDefault(q => q.Id == id);
    }

    public IEnumerable<Note> ReadAllNotes()
    {
        return _dbContext.NoteDb.Include(n => n.FlowNode);
    }

    public void CreateNote(Note note)
    {
        _dbContext.NoteDb.Add(note);
        _dbContext.SaveChanges();
    }

    public void UpdateNote(Note note)
    {
        _dbContext.NoteDb.Update(note);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Question

    public Question ReadQuestion(int id)
    {
        return _dbContext.QuestionDb.Include(q => q.AnswerNodes).SingleOrDefault(q => q.Id == id);
    }

    public IEnumerable<Question> ReadAllQuestions()
    {
        return _dbContext.QuestionDb.Include(q => q.AnswerNodes);
    }

    public void CreateQuestion(Question question)
    {
        _dbContext.QuestionDb.Add(question);
        _dbContext.SaveChanges();
    }

    public void UpdateQuestion(Question question)
    {
        _dbContext.QuestionDb.Update(question);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Information

    public Information ReadInformation(int id)
    {
        return _dbContext.InformationDb.SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<Information> ReadAllInformation()
    {
        return _dbContext.InformationDb;
    }

    public void CreateInformation(Information information)
    {
        _dbContext.InformationDb.Add(information);
        _dbContext.SaveChanges();
    }

    public void UpdateInformation(Information information)
    {
        _dbContext.InformationDb.Update(information);
        _dbContext.SaveChanges();
    }

    #endregion

    #region participation

    public Participation ReadParticipation(int id)
    {
        return _dbContext.ParticipationDb.Include(p => p.ParticipationQuestionAnswers)
            .SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<Participation> ReadAllParticipations()
    {
        return _dbContext.ParticipationDb.Include(p => p.ParticipationQuestionAnswers);
    }

    public void CreateParticipation(Participation participation)
    {
        _dbContext.ParticipationDb.Add(participation);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipation(Participation participation)
    {
        _dbContext.ParticipationDb.Update(participation);
        _dbContext.SaveChanges();
    }

    #endregion

    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id)
    {
        return _dbContext.ParticipationQuestionAnswerDb.Include(e => e.ParticipationQuestionAnswerOptions)
            .SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<ParticipationQuestionAnswer> ReadAllParticipationQuestionAnswers()
    {
        return _dbContext.ParticipationQuestionAnswerDb.Include(e => e.ParticipationQuestionAnswerOptions);
    }

    public void CreateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _dbContext.ParticipationQuestionAnswerDb.Add(participationQuestionAnswer);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _dbContext.ParticipationQuestionAnswerDb.Update(participationQuestionAnswer);
        _dbContext.SaveChanges();
    }

    #endregion

    #region ParticipationQuestionAnswerOption

    public ParticipationQuestionAnswerOption ReadParticipationQuestionAnswerOption(int id)
    {
        return _dbContext.ParticipationQuestionAnswerOptionDb.SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<ParticipationQuestionAnswerOption> ReadAllParticipationQuestionAnswerOptions()
    {
        return _dbContext.ParticipationQuestionAnswerOptionDb;
    }

    public void CreateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _dbContext.ParticipationQuestionAnswerOptionDb.Add(participationQuestionAnswerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _dbContext.ParticipationQuestionAnswerOptionDb.Update(participationQuestionAnswerOption);
        _dbContext.SaveChanges();
    }

    #endregion

    public Guide ReadGuide(string id)
    {
        return _dbContext.Guides.Include(g => g.SubTheme).SingleOrDefault(g => g.Id == id);
    }

    public IEnumerable<Guide> ReadAllGuides()
    {
        return _dbContext.Guides;
    }

    public void UpdateGuide(Guide guide)
    {
        _dbContext.Guides.Update(guide);
        _dbContext.SaveChanges();
    }

    public void UpdateManager(Manager manager)
    {
        _dbContext.Managers.Update(manager);
        _dbContext.SaveChanges();
    }

    public void CreateParticipantEmail(ParticipantEmail participantEmail)
    {
        _dbContext.ParticipantEmails.Add(participantEmail);
        _dbContext.SaveChanges();
    }
}