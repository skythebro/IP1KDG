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
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(q);
        maxValue.SetNextNode(q);
        question.AddAnswer(minValue);
        question.AddAnswer(maxValue);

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