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
        var subTheme = _dbContext.SubThemeDb
            .FirstOrDefault(st => st.subThemeFlows.Any(f => f.Id == flowId));
        //throw new NotImplementedException();
        var currentFlow = ReadFlow(flowId);
        
        Flow updatedFlow;
        if (currentFlow is LinearFlow)
        {
            updatedFlow = new LinearFlow(currentFlow.Name, currentFlow.Description, currentFlow.CreatedBy);
        }
        else
        {
            updatedFlow = new CircularFlow(currentFlow.Name, currentFlow.Description, currentFlow.CreatedBy);
            
        }
        updatedFlow.Id = 0;
        updatedFlow.FlowNodes = flowNodes.ToList();
        // add the new flow to the subtheme of the original flow
        subTheme.AddFlow(updatedFlow);


        Console.WriteLine("------------------------------------------------");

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
        Console.WriteLine("------------------------------------------------");
        // var changedIds = new int[2];
        UpdateFlowChanges(updatedFlow, flowId);
        // foreach (var node in flowNodes)
        // {
        //     if (existingFlow.FlowNodes.Exists(n => n.Id == node.Id))
        //     {
        //         UpdateFlowNode(node);
        //     }
        //     else
        //     {
        //         CreateFlowNode(existingFlow, node);
        //         
        //         //GET THE ID OF THE NEWLY ADDED NODE AND ADD IT TO THE CHANGED IDS
        //     }
        // }
    }

    #endregion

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

//     public void UpdateFlowChanges(Flow updatedFlow)
// {
//     // Load the existing Flow from the database
//     var existingFlow = _dbContext.FlowDb
//         .Include(f => f.FlowNodes)
//             .ThenInclude(fn => (fn as Question).AnswerNodes)
//         .SingleOrDefault(f => f.Id == updatedFlow.Id);
//
//     // Keep a mapping of old FlowNode IDs to new FlowNode IDs
//     var idMapping = new Dictionary<int, int>();
//
//     // Clear the FlowNodes collection of the existing Flow
//     existingFlow.FlowNodes.Clear();
//
//     // For each FlowNode in the updated Flow
//     foreach (var flowNode in updatedFlow.FlowNodes)
//     {
//         // If the FlowNode is a QuestionNode and has AnswerNodes
//         if (flowNode is Question questionNode && questionNode.AnswerNodes.Any())
//         {
//             // Keep the old ID
//             var oldId = flowNode.Id;
//
//             // Reset its ID to 0
//             flowNode.Id = 0;
//
//             // Add it to the FlowNodes collection of the existing Flow
//             existingFlow.FlowNodes.Add(flowNode);
//             Question question = (Question)flowNode;
//             // Add it to the FlowNodes DbSet
//             _dbContext.FlowNodeDb.Add(question);
//
//             _dbContext.SaveChanges();
//             
//             // Keep the new ID
//             var newId = question.Id;
//
//             // Add the old ID and new ID to the mapping
//             idMapping.Add(oldId, newId);
//         }
//     }
//
//     // Save the changes to the database
//     _dbContext.FlowDb.Update(existingFlow);
//     _dbContext.SaveChanges();
//
//     // For each FlowNode in the updated Flow
//     foreach (var flowNode in updatedFlow.FlowNodes)
//     {
//         // If the FlowNode is a QuestionNode and has AnswerNodes
//         if (flowNode is Question questionNode && questionNode.AnswerNodes.Any())
//         {
//             // For each AnswerNode in the FlowNode
//             foreach (var answerNode in questionNode.AnswerNodes)
//             {
//                 // Update the NextNodeId property based on the mapping
//                 if (idMapping.ContainsKey(answerNode.NextNodeId.Value))
//                 {
//                     answerNode.NextNodeId = idMapping[answerNode.NextNodeId.Value];
//                 }
//             }
//         }
//         // If the FlowNode is an Information node
//         else if (flowNode is Information informationNode)
//         {
//             // Update the NextNodeId property based on the mapping
//             if (idMapping.ContainsKey(informationNode.NextNodeId.Value))
//             {
//                 informationNode.NextNodeId = idMapping[informationNode.NextNodeId.Value];
//             }
//         }
//     }
//
//     // Save the changes to the database
//     UpdateFlow(existingFlow);
// }

    public void UpdateFlowChanges(Flow updatedFlow, int originalFlowId)
    {
        // Create a dictionary to map old IDs to new IDs for FlowNodes
        Dictionary<int, int> idMap = new Dictionary<int, int>();

        // Create a list to store AnswerOptions and their associated Question node's old ID and NextNodeId
        List<(int questionOldId, AnswerOption answerOption)> answerOptionsList = new List<(int, AnswerOption)>();

        // Set the IDs of the FlowNodes inside updatedFlow to 0 and keep track of old IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            // Save the old ID
            int oldId = node.Id;

            // Set the ID to 0
            node.Id = 0;

            // Add the old ID to the idMap (we will update the value later)
            idMap.Add(oldId, 0);

            // If the node is a Question, remove its AnswerOptions and add them to the list
            if (node is Question questionNode)
            {
                foreach (var answerOption in questionNode.AnswerNodes)
                {
                    answerOptionsList.Add((oldId, answerOption));
                }

                questionNode.AnswerNodes.Clear();
            }
        }

        // Add the updated Flow to the database to generate the IDs
        _dbContext.FlowDb.Add(updatedFlow);
        _dbContext.SaveChanges();

        // Retrieve the updated Flow from the database without tracking
        updatedFlow = _dbContext.FlowDb
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes).ThenInclude(answerOption => answerOption.NextNode)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == updatedFlow.Id);




        if (updatedFlow == null)
        {
            Console.WriteLine("Updatedflow is null");
            return;
        }
        
        // Update the idMap with the new IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            idMap[node.Id] = node.Id;
        }

        // Re-add the AnswerOptions to their respective Question nodes and update their NextNodeId
        foreach (var (questionOldId, answerOption) in answerOptionsList)
        {
            if (idMap.ContainsKey(questionOldId))
            {
                var questionNewId = idMap[questionOldId];
                var questionNode = updatedFlow.FlowNodes.OfType<Question>().SingleOrDefault(q => q.Id == questionNewId);
                if (questionNode != null)
                {
                    if (answerOption.NextNodeId != null && idMap.ContainsKey(answerOption.NextNodeId.Value))
                    {
                        answerOption.NextNodeId = idMap[answerOption.NextNodeId.Value];
                    }

                    // Find the same Question node in updatedFlow.FlowNodes and add the AnswerOption to it
                    var updatedQuestionNode = updatedFlow.FlowNodes.OfType<Question>().SingleOrDefault(q => q.Id == questionNode.Id);
                    Console.WriteLine("Checking if updatedQuestionNode is null");
                    if (updatedQuestionNode != null)
                    {
                        Console.WriteLine("Adding AnswerOption to QuestionNode");
                        updatedQuestionNode.AnswerNodes.Add(answerOption);
                    }
                }
            }
        }

        // Update the NextNodeId of AnswerNodes and Information nodes using the idMap
        foreach (var node in updatedFlow.FlowNodes)
        {
            if (node is Question questionNode)
            {
                foreach (var answer in questionNode.AnswerNodes)
                {
                    // If the AnswerNode does not have a NextNode, set NextNodeId to null
                    if (answer.NextNode == null)
                    {
                        answer.NextNodeId = null;
                    }
                    // Otherwise, update the NextNodeId using the idMap
                    else if (answer.NextNodeId != null && idMap.ContainsKey(answer.NextNodeId.Value))
                    {
                        answer.NextNodeId = idMap[answer.NextNodeId.Value];
                    }
                }
            }
            // else if (node is Information informationNode)
            // {
            //     // Update the NextNodeId of Information node using the idMap
            //     if (informationNode.NextNodeId != null && idMap.ContainsKey(informationNode.NextNodeId.Value))
            //     {
            //         informationNode.NextNodeId = idMap[informationNode.NextNodeId.Value];
            //     }
            // }
        }

        // Load the existing Flow from the database using the originalFlowId
        var existingFlow = _dbContext.FlowDb
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == originalFlowId);

        
        // Remove the existing Flow from the DbContext
        _dbContext.FlowDb.Remove(existingFlow);

        // Save the changes to the DbContext
        _dbContext.SaveChanges();

        // Update the updated Flow in the DbContext
        _dbContext.FlowDb.Update(updatedFlow);

        // Save the changes to the DbContext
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