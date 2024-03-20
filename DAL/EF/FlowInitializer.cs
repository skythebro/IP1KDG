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
        MainSeeder(context);
        
        context.SaveChanges();
        context.ChangeTracker.Clear();

    }

    private static void MainSeeder(FlowDbContext context)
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
        Answer a1 = new Answer("Vooruit");
        Answer a2 = new Answer("Groen");
        Answer a3 = new Answer("CD&V");
        Answer a4 = new Answer("Open VLD");
        Answer a5 = new Answer("NVA");
        Answer a6 = new Answer("Vlaams Belang");
        
        foreach (var question1AnswerNode in question1._answerNodes)
        {
            question1AnswerNode.SetNextNode(question2);
        }
        
        Question question3 = new Question
        {
            _active = false,
            _question = "Bent u tevreden met de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Range,
            _answerNodes = new List<Answer>()
        };
        
        a1.SetNextNode(question3);
        a2.SetNextNode(question3);
        a3.SetNextNode(question3);
        a4.SetNextNode(question3);
        a5.SetNextNode(question3);
        a6.SetNextNode(question3);
        question2.AddAnswer(a1);
        question2.AddAnswer(a2);
        question2.AddAnswer(a3);
        question2.AddAnswer(a4);
        question2.AddAnswer(a5);
        question2.AddAnswer(a6);
        
        
        
        
        Question question4 = new Question
        {
            _active = false,
            _question = "Wat vindt u van de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Open,
            _answerNodes = new List<Answer>()
        };
        
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(question4);
        maxValue.SetNextNode(question4);
        question3.AddAnswer(minValue);
        question3.AddAnswer(maxValue);
        
        context.questionDb.AddRange(question1,question2,question3,question4);
        context.answerDb.AddRange(question1._answerNodes);
        context.answerDb.AddRange(question2._answerNodes);
        context.answerDb.AddRange(question3._answerNodes);
        context.answerDb.AddRange(question4._answerNodes);
        
        Information info = new Information
        {
            _active = false,
            _text = "We zullen u enkele vragen stellen om een beter beeld te krijgen van uw politieke voorkeur."
        };
        
        Information info2 = new Information
        {
            _active = false,
            _text = "Heeft u vragen over de vragenlijst? Neem dan contact op."
        };
        info.SetNextNode(question1);
        Answer empty = new Answer("");
        empty.SetNextNode(info2);
        question4.AddAnswer(empty);
        
        context.informationDb.AddRange(info,info2);
        context.questionDb.AddRange(question1,question2,question3,question4);
    }
    

}