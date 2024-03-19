using Castle.Core.Logging;
using Domain.Flows.FlowComponents;
using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace DAL.EF;

public class FlowInitializer
{
    private static bool _isDatabaseCreated = false;
    
    public static void Initialize(FlowDbContext context,bool recreateDatabase)
    {
        
        if (_isDatabaseCreated) return;
        if (recreateDatabase)
        {
            Console.WriteLine("delete database...");
            context.Database.EnsureDeleted();
        }

        if (context.Database.EnsureCreated())
        {
            Console.WriteLine("Seeding database...");
            Seed(context);
        }

        _isDatabaseCreated = true;
        Console.WriteLine("database created");
    }
    private static void Seed(FlowDbContext context)
    {

        Question question1 = new Question
        {
            _active = false,
            _question = "test",
            _type = QuestionType.MultipleChoice,
            _answerNodes = new List<Answer>(),
        };
        question1.AddAnswer(new Answer("hoi"));
        question1.AddAnswer(new Answer("hey"));
        question1.AddAnswer(new Answer("allo"));
        question1.AddAnswer(new Answer("yes sir"));

        Question question2 = new Question
        {
            _active = false,
            _question = "test",
            _type = QuestionType.SingleChoice,
            _answerNodes = new List<Answer>(),
        };
        question2.AddAnswer(new Answer("hoi"));
        question2.AddAnswer(new Answer("hey"));
        question2.AddAnswer(new Answer("allo"));
        question2.AddAnswer(new Answer("yes sir"));
        foreach (var question1AnswerNode in question1._answerNodes)
        {
            question1AnswerNode.SetNextNode(question2);
        }
        
        context.questionDb.AddRange(question1,question2);
        context.answerDb.AddRange(question1._answerNodes);
        context.SaveChanges();
        
        context.ChangeTracker.Clear();

    }
    
}