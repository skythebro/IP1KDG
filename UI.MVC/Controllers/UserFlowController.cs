using System.Diagnostics;
using BL;
using Domain.Flows;
using Domain.Flows.FlowComponents;
using Microsoft.AspNetCore.Mvc;
using UI.MVC.Models;
using UI.MVC.Models.Interfaces;
using UI.MVC.Models.Interfaces.ViewModels;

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
    
    private IFlowViewModel CreateViewModel(int? id)
    {
        if (id == null)
        {
            return null;
        }
        FlowNode node = _flowManager.GetFlowNode((int)id);

        switch (node)
        {
            case Information informationNode:
                return new InformationViewModel(informationNode, informationNode._text, informationNode.NextNodeId);
            case Question questionNode:
                // Load associated answer nodes for question node
                questionNode = _flowManager.GetQuestion(questionNode._id);

                return new QuestionViewModel(questionNode);
            default:
                return null;
        }
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        var viewModel = CreateViewModel(1); // hard coded, needs to get startingnode from flow eventually
        
        if (viewModel == null)
        {
            return NotFound();
        }
        
        return View(viewModel);
    }
    [HttpPost]
    public IActionResult FlowNodeView(int? answerOptionId)
    {
        if (answerOptionId == null) return RedirectToAction("EndPage");
        
        AnswerOption selectedAnswer = _flowManager.GetAnswerOption((int)answerOptionId);
        int? id = selectedAnswer.NextNodeId;
        var viewModel = CreateViewModel(id);
        
        return View(viewModel);

    }
    
    [HttpGet]
    public IActionResult EndPage()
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