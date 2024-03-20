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
            _question = "Met welke uitspraken gaat u akkoord?",
            _type = QuestionType.MultipleChoice,
            _answerNodes = new List<Answer>(),
        };
        question1.AddAnswer(new Answer("Er moet meer geïnvesteerd worden in het openbaar vervoer"));
        question1.AddAnswer(new Answer("Ik heb het gevoel dat de politiek niet naar mij luistert"));
        question1.AddAnswer(new Answer("Het budget van Vlaanderen moet beter verdeeld worden over de verschillende doeleinden"));
        question1.AddAnswer(new Answer("Er is geen enkele partij die mijn belangen behartigt"));

        Question question2 = new Question
        {
            _active = false,
            _question = "Op welke partij zal u hoogstwaarschijnlijk stemmen?",
            _type = QuestionType.SingleChoice,
            _answerNodes = new List<Answer>(),
        };
        question2.AddAnswer(new Answer("Vooruit"));
        question2.AddAnswer(new Answer("Groen"));
        question2.AddAnswer(new Answer("CD&V"));
        question2.AddAnswer(new Answer("Open VLD"));
        question2.AddAnswer(new Answer("NVA"));
        question2.AddAnswer(new Answer("Vlaams Belang"));
        foreach (var question1AnswerNode in question1._answerNodes)
        {
            question1AnswerNode.SetNextNode(question2);
        }
        
        Question question3 = new Question
        {
            _active = false,
            _question = "Wat vindt u van de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.MultipleChoice,
            _answerNodes = new List<Answer>()
        };
        Question question4 = new Question
        {
            _active = false,
            _question = "Wat vindt u van de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.MultipleChoice,
            _answerNodes = new List<Answer>()
        };
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(question4);
        maxValue.SetNextNode(question4);
        question4.AddAnswer(minValue);
        question4.AddAnswer(maxValue);
        
        context.questionDb.AddRange(question1,question2,question3,question4);
        context.answerDb.AddRange(question1._answerNodes);
        context.SaveChanges();
        
        context.ChangeTracker.Clear();

    }
    
}