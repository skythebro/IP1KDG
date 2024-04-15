using Castle.Core.Logging;
using Domain.Flows;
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
        SetUpParticipation(context);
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
            _answerNodes = new List<AnswerOption>(),
        };

        Question question2 = new Question
        {
            _active = false,
            _question = "Op welke partij zal u hoogstwaarschijnlijk stemmen?",
            _type = QuestionType.SingleChoice,
            _answerNodes = new List<AnswerOption>(),
        };

        Question question3 = new Question
        {
            _active = false,
            _question = "Wat vindt u van de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Open,
            _answerNodes = new List<AnswerOption>()
        };
        Question question4 = new Question
        {
            _active = false,
            _question = "Bent u tevreden met de huidige politieke situatie in Antwerpen?",
            _type = QuestionType.Range,
            _answerNodes = new List<AnswerOption>()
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
        AnswerOption q1answer1 = new AnswerOption("Er moet meer geïnvesteerd worden in het openbaar vervoer");
        AnswerOption q1answer2 = new AnswerOption("Ik heb het gevoel dat de politiek niet naar mij luistert");
        AnswerOption q1answer3 =
            new AnswerOption("Het budget van Vlaanderen moet beter verdeeld worden over de verschillende doeleinden");
        AnswerOption q1answer4 = new AnswerOption("Er is geen enkele partij die mijn belangen behartigt");
        AnswerOption a1 = new AnswerOption("Vooruit");
        AnswerOption a2 = new AnswerOption("Groen");
        AnswerOption a3 = new AnswerOption("CD&V");
        AnswerOption a4 = new AnswerOption("Open VLD");
        AnswerOption a5 = new AnswerOption("NVA");
        AnswerOption a6 = new AnswerOption("Vlaams Belang");
        AnswerOption minValue = new AnswerOption(1.ToString());
        AnswerOption maxValue = new AnswerOption(5.ToString());
        AnswerOption empty = new AnswerOption("");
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
        context.answerOptionDb.AddRange(question1._answerNodes);
        context.answerOptionDb.AddRange(question2._answerNodes);
        context.answerOptionDb.AddRange(question3._answerNodes);
        context.answerOptionDb.AddRange(question4._answerNodes);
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

    private static void SetUpParticipation(FlowDbContext context)
    {
        // Create a new participation this is a test participations shouldnt be made here
        var questions = context.questionDb.Include(question => question._answerNodes).ToList();
        Participation participation = new Participation();
        List<ParticipationQuestionAnswer> participationQuestionAnswers = questions.Select(question => new ParticipationQuestionAnswer { Participation = participation, ParticipationId = participation._id, Question = question, QuestionId = question._id, AnswerOption = question._answerNodes!.First(), AnswerOptionId = question._answerNodes!.First()._id}).ToList();
        participation._participationQuestionAnswers = participationQuestionAnswers;
        participation.StopParticipation();
        context.participationDb.Add(participation);
        context.ParticipationQuestionAnswerDb.AddRange(participationQuestionAnswers);
        
        context.SaveChanges();
    }

}