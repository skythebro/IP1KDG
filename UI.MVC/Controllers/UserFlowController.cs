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
    [HttpGet]
    public IActionResult Index()
    {
        Information node = _flowManager.GetInformation(1);

        // Determine the type of node and create the appropriate view model
        if (node._id == 1)
        {
            Console.WriteLine("informationNode._nextNode._id: " + node._nextNode._id);
            var viewModel = new InformationViewModel(node, node._text, node._nextNode._id);

            return View(viewModel);
        }
        //ToDo: Fix it so we views can use different viewmodels based on nextnode type
        // else if (node is Question questionNode)
        // {
        //     var viewModel = new QuestionViewModel(questionNode);
        //
        //     return View("QuestionView", viewModel);
        // }
        else
        {
            // Handle other types of nodes or unexpected scenarios
            return NotFound();
        }
    }

    [HttpGet]
    public IActionResult SingleChoiceQuestion(int id)
    {
        Console.WriteLine(id);
        Question question;
        if (id > 0)
        {
            question = _flowManager.GetQuestion(id);
            Console.WriteLine(question.GetAnswerNodes().Count);
        }
        else
        {
            question = new Question(QuestionType.MultipleChoice, "Test Question");
            question.AddAnswer(new Answer("Answer1"));
            question.AddAnswer(new Answer("Answer2"));
            question.AddAnswer(new Answer("Answer3"));
            question.AddAnswer(new Answer("Answer4"));
        }

        return View(question);
    }

    [HttpGet]
    public IActionResult RangeQuestion(int id)
    {
        Question question = _flowManager.GetQuestion(id);
        if (question == null)
        {
            question = new Question(QuestionType.Range, "abcdef");
        }
        Answer minValue = new Answer(1.ToString());
        Answer maxValue = new Answer(5.ToString());
        minValue.SetNextNode(question);
        maxValue.SetNextNode(question);
        question.AddAnswer(minValue);
        question.AddAnswer(maxValue);
        
        return View(question);
    }
    
    [HttpGet]
    public IActionResult MultiChoiceQuestion(int id)
    {
        Console.WriteLine(id);
        Question question;
        if (id > 0)
        {
            question = (Question)_flowManager.GetFLowNode(id);
        }
        else {
            question = new Question(QuestionType.MultipleChoice, "Test Question");
            question.AddAnswer(new Answer("Answer1"));
            question.AddAnswer(new Answer("Answer2"));
            question.AddAnswer(new Answer("Answer3"));
            question.AddAnswer(new Answer("Answer4"));
        }
        
        return View(question);
    }
    
    // is dees eig nog nodig?
    [HttpPost]
    public IActionResult SendResult(QuestionViewModel questionViewModel)
    {
        var nextNode = questionViewModel.SelectedAnswer.GetNextNode();
        if (nextNode is Question questionNode)
        {
            switch (questionNode.GetQuestionType())
            {
                case QuestionType.MultipleChoice:
                    return RedirectToAction("MultiChoiceQuestion");
                case QuestionType.SingleChoice:
                    return RedirectToAction("SingleChoiceQuestion");
                case QuestionType.Range:
                    return RedirectToAction("RangeQuestion");
                case QuestionType.Open:
                    return RedirectToAction("OpenQuestion");
            }
        }
        return Error();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpGet]
    public IActionResult OpenQuestion(int id)
    {
        Question question;
        if (id > 0)
        {
            question = _flowManager.GetQuestion(id);
            Console.WriteLine(question.GetAnswerNodes().Count);
        }
        else {
            question = new Question(QuestionType.MultipleChoice, "Test Question");
        }

        return View(question);
    }

    [HttpGet]
    public IActionResult Information(int id)
    {
        //Temp solution 
        // information = new Information(
        //     "De lokale verkiezingen komen er aan! " +
        //     "Om je te helpen om een keuze te maken, " +
        //     "en een algemeen beeld te krijgen over de mening van de gemiddelde Antwerpenaar, " +
        //     "hebben wij deze vragenlijst opgesteld. " +
        //     "Deze vragenlijst is volledig anoniem en zal ongeveer 5 minuten van je tijd in beslag nemen. " +
        //     "Alvast bedankt voor je medewerking!");
        // //
        // InformationViewModel i = new InformationViewModel(information, "Lokale Verkiezingen 2024");
        //
        
        Information node = _flowManager.GetInformation(id);

        // Determine the type of node and create the appropriate view model
        if (node._id == id)
        {
            var viewModel = new InformationViewModel(node, node._text, node.NextNodeId);

            return View(viewModel);
        }

        return null;
    }
    
    [HttpGet]
    public IActionResult EndPage()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult UserInfo()
    {
        return View();
    }

    [HttpPost]
    public IActionResult UserInfo(string username, string email, string password)
    {
        return RedirectToAction("Index");
    }
    
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}