using System.Diagnostics;
using System.Text.Json;
using BL;
using Domain.Flows.FlowComponents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class UserFlowController : Controller
{
    private readonly ILogger<UserFlowController> _logger;
    private readonly IFlowManager _flowManager;
    public UserFlowController(ILogger<UserFlowController> logger, IFlowManager flowManager)
    {
        _logger = logger;
        _flowManager = flowManager;
    }

    public IActionResult Index()
    {
        Question question = _flowManager.GetQuestion(1);
        return View(question);
    }
    
    [HttpGet]
    public IActionResult SingleChoiceQuestion(Question question)
    {
        Question q = new Question(QuestionType.SingleChoice, "abcdef");
        for (int i = 0; i < 4; i++)
        {
            Answer a = new Answer("Answer" + i);
            a.SetNextNode(q);
            question.AddAnswer(a);
        }
        QuestionViewModel qvm = new QuestionViewModel();
        qvm.Question = question;
        return View(qvm);
    }
    [HttpGet]
    public IActionResult RangeQuestion(Question question)
    {
        Question q = new Question(QuestionType.Range, "abcdef");
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(q);
        maxValue.SetNextNode(q);
        question.AddAnswer(minValue);
        question.AddAnswer(maxValue);

        QuestionViewModel qvm = new QuestionViewModel(question);
        return View(qvm);
    }

    [HttpGet]
    public IActionResult OpenQuestion(Question question)
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult MultiChoiceQuestion(int id)
    {
        Question question = _flowManager.GetQuestion(id);
        Console.WriteLine(question.GetAnswerNodes().Count);
        return View(question);
    }
    [HttpPost]
    public IActionResult SendResult(QuestionViewModel questionViewModel)
    {
        var nextNode = questionViewModel.SelectedAnswer.GetNextNode();
        if (nextNode is Question questionNode)
        {
            if (questionNode.GetQuestionType() == QuestionType.MultipleChoice)
            {
                return RedirectToAction("MultiChoiceQuestion");
            }
            else if (questionNode.GetQuestionType() == QuestionType.SingleChoice)
            {
                return RedirectToAction("SingleChoiceQuestion");
            }
            else if (questionNode.GetQuestionType() == QuestionType.Range)
            {
                return RedirectToAction("RangeQuestion");
            }
            else if (questionNode.GetQuestionType() == QuestionType.Open)
            {
                return RedirectToAction("OpenQuestion");
            }
            
        }
        return Error();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    
    [HttpGet]
    public IActionResult OpenQuestion(Question question)
    {
        Question q = new Question(QuestionType.Open, "Wat vindt u van de huidige politieke situatie in Antwerpen?");
        QuestionViewModel qvm = new QuestionViewModel(q);
        return View(qvm);
    }
    
    [HttpGet]
    public IActionResult Information(Information information)
    {
        //Temp solution
        information = new Information(
            "De lokale verkiezingen komen er aan! " +
            "Om je te helpen om een keuze te maken, " +
            "en een algemeen beeld te krijgen over de mening van de gemiddelde Antwerpenaar, " +
            "hebben wij deze vragenlijst opgesteld. " +
            "Deze vragenlijst is volledig anoniem en zal ongeveer 5 minuten van je tijd in beslag nemen. " +
            "Alvast bedankt voor je medewerking!");
        //
        InformationViewModel i = new InformationViewModel(information, "Lokale Verkiezingen 2024");
        return View(i);
    }
    
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    public IActionResult Information()
    {
        Information info = new Information("Lorem ipsum dolor sit amet, consectetur adipiscing elit. Donec sagittis elit ultrices turpis maximus bibendum. Donec vel ante eu mauris tristique finibus nec nec felis. In hac habitasse platea dictumst. Donec feugiat finibus mauris et sodales. Nulla luctus tellus justo, nec cursus orci facilisis ac. Quisque orci felis, cursus at luctus vitae, malesuada vitae tellus. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Donec id metus quam. Nulla bibendum nunc ligula, non cursus nunc vestibulum id. Aenean lacinia ante vel malesuada tristique. Aenean urna neque, gravida tincidunt sagittis sed, tincidunt et ante. Donec et gravida magna, sed mattis velit. Maecenas eleifend lorem nec felis commodo dictum. Nunc sit amet lacus consequat, hendrerit justo et, ultrices lorem. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos.");


        return View(info);
    }
}