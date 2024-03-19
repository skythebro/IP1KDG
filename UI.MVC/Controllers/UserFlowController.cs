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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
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

    [HttpGet]
    public IActionResult RangeQuestion(Question question)
    {
        QuestionViewModel qvm = new QuestionViewModel(question);
        Question test = new Question(true, QuestionType.Range, "TestQuestion");
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(test);
        maxValue.SetNextNode(test);
        question.AddAnswer(minValue);
        question.AddAnswer(maxValue);


        return View(qvm);
    }
    
    public IActionResult Information()
    {
        Information info = new Information("TestInformation, UFDKJFWFWHBJFHJLWBBGHJKGHWBGHWJFBGJKHBGHWGBFWKH");


        return View(info);
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}