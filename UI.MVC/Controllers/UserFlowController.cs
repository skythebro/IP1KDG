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
        Console.WriteLine(question._id + "    " + question.GetQuestionText());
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
        for (int i = 0; i < 2; i++)
        {
            Answer a = new Answer("" + i);
            a.SetNextNode(q);
            question.AddAnswer(a);
        }
        QuestionViewModel qvm = new QuestionViewModel();
        qvm.Question = question;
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
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}