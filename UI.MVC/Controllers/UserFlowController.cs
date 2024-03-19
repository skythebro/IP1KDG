using System.Diagnostics;
using Domain.Flows.FlowComponents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class UserFlowController : Controller
{
    private readonly ILogger<UserFlowController> _logger;

    public UserFlowController(ILogger<UserFlowController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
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
        QuestionViewModel qvm = new QuestionViewModel(question);
        return View(qvm);
    }
    [HttpGet]
    public IActionResult RangeQuestion(Question question)
    {
        Question q = new Question(QuestionType.Range, "abcdef");
        for (int i = 0; i < 2; i++)
        {
            Answer a = new Answer("" + i);
            a.SetNextNode(q);
            question.AddAnswer(a);
        }
        QuestionViewModel qvm = new QuestionViewModel(question);
        return View(qvm);
    }
    /*[HttpPost]
    public IActionResult SendResult(IFlowNode nextnode)
    {
        if (typeof(Question) == nextnode.GetType())
        {
            
        }
        return RedirectToAction(nextnode);
    }*/
    
    [HttpGet]
    public IActionResult MultiChoiceQuestion(Question question)
    {
        Question q = new Question(QuestionType.MultipleChoice,"Beep Boop Meow?");
        for (int i = 0; i < 4; i++)
        {
            Answer a = new Answer("Answer" + i);
            a.SetNextNode(q);
            question.AddAnswer(a);
        }
        QuestionViewModel qvm = new QuestionViewModel(question);
        return View(qvm);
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
}