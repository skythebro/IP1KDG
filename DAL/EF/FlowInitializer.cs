using Castle.Core.Logging;
using Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace DAL.EF;

public class FlowInitializer
{
    private static bool _isDatabaseCreated = false;

    public static void Initialize(FlowDbContext context, bool recreateDatabase)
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
        SetNextNodes(context);
    }

    private static void MainSeeder(FlowDbContext context)
    {
        // Define questions, answers, and information nodes as before

        // Add questions, answers, and information nodes to the context
        Question question1 = new Question
        {
            _active = false,
            _question = "Met welke uitspraken gaat u akkoord?",
            _type = QuestionType.MultipleChoice,
            _answerNodes = new List<Answer>(),
        };

        Question question2 = new Question
        {
            _active = false,
            _question = "Op welke partij zal u hoogstwaarschijnlijk stemmen?",
            _type = QuestionType.SingleChoice,
            _answerNodes = new List<Answer>(),
        };

        Question question3 = new Question
        {
            _active = false,
            _question = "Wat vindt u van de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Open,
            _answerNodes = new List<Answer>()
        };
        Question question4 = new Question
        {
            _active = false,
            _question = "Bent u tevreden met de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Range,
            _answerNodes = new List<Answer>()
        };
        Information info = new Information
        {
            _active = false,
            _text =
                "De lokale verkiezingen komen er aan! \n                 Om je te helpen om een keuze te maken,  \n                 en een algemeen beeld te krijgen over de mening van de gemiddelde Antwerpenaar,  \n                hebben wij deze vragenlijst opgesteld.  \n                 Deze vragenlijst is volledig anoniem en zal ongeveer 5 minuten van je tijd in beslag nemen.  \n                 Alvast bedankt voor je medewerking!"
        };

        Information info2 = new Information
        {
            _active = false,
            _text = "Heeft u vragen over de vragenlijst? Neem dan contact op."
        };
        Answer q1answer1 = new Answer("Er moet meer geïnvesteerd worden in het openbaar vervoer");
        Answer q1answer2 = new Answer("Ik heb het gevoel dat de politiek niet naar mij luistert");
        Answer q1answer3 =
            new Answer("Het budget van Vlaanderen moet beter verdeeld worden over de verschillende doeleinden");
        Answer q1answer4 = new Answer("Er is geen enkele partij die mijn belangen behartigt");
        Answer a1 = new Answer("Vooruit");
        Answer a2 = new Answer("Groen");
        Answer a3 = new Answer("CD&V");
        Answer a4 = new Answer("Open VLD");
        Answer a5 = new Answer("NVA");
        Answer a6 = new Answer("Vlaams Belang");
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        Answer empty = new Answer("");
        question1.AddAnswer(q1answer1);
        question1.AddAnswer(q1answer2);
        question1.AddAnswer(q1answer3);
        question1.AddAnswer(q1answer4);
        question2.AddAnswer(a1);
        question2.AddAnswer(a2);
        question2.AddAnswer(a3);
        question2.AddAnswer(a4);
        question2.AddAnswer(a5);
        question2.AddAnswer(a6);
        question3.AddAnswer(empty);
        question4.AddAnswer(maxValue);
        question4.AddAnswer(minValue);
        
        context.questionDb.AddRange(question1, question2, question3, question4);
        context.answerDb.AddRange(question1._answerNodes);
        context.answerDb.AddRange(question2._answerNodes);
        context.answerDb.AddRange(question3._answerNodes);
        context.answerDb.AddRange(question4._answerNodes);
        context.informationDb.AddRange(info, info2);

        // Save changes to persist data and generate IDs
        context.SaveChanges();
        context.ChangeTracker.Clear();
        // Call the method to set NextNode connections
        SetNextNodes(context);

        // Save changes again to persist the updated NextNode connections
        context.SaveChanges();
        context.ChangeTracker.Clear();
    }

    private static void SetNextNodes(FlowDbContext context)
    {
        // Retrieve questions, answers, and information nodes from the database
        var questions = context.questionDb.Include(question => question._answerNodes).ToList();
        var informationNodes = context.informationDb.ToList();

        Question question1 = questions[0];
        Question question2 = questions[1];
        Question question3 = questions[2];
        Question question4 = questions[3];
        Information info1 = informationNodes[0];
        Information info2 = informationNodes[1];
        
        
        foreach (var question1AnswerNode in question1._answerNodes)
        {
            question1AnswerNode.SetNextNode(question2);
        }

        foreach (var question2AnswerNode in question2._answerNodes)
        {
            question2AnswerNode.SetNextNode(question3);
        }

        foreach (var question3AnswerNode in question3._answerNodes)
        {
            question3AnswerNode.SetNextNode(question4);
        }
        
        info1._nextNode = question1;
        info2._nextNode = question1;
        
        context.SaveChanges();
    }
}