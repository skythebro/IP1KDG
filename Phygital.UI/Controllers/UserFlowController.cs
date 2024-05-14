using System.Diagnostics;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Phygital.BL;
using Phygital.Domain.Themes;
using Phygital.UI.Models;
using Phygital.UI.Models.Interfaces;
using Phygital.UI.Models.Interfaces.ViewModels;
using QRCoder;
using SixLabors.ImageSharp;
using Phygital.UI.Hubs;

namespace Phygital.UI.Controllers;

public class UserFlowController : Controller
{
    private readonly IFlowManager _flowManager;
    private readonly UnitOfWork _uow;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IThemeManager _themeManager;
    private readonly IWebHostEnvironment _environment;
    private readonly IHubContext<FlowHub> _hubContext;
    private readonly IHttpContextAccessor _httpContextAccessor;


    public UserFlowController(ILogger<UserFlowController> logger, IFlowManager flowManager, UnitOfWork uow,
        UserManager<IdentityUser> userManager, IThemeManager themeManager, IWebHostEnvironment environment,
        IHubContext<FlowHub> hubContext, IHttpContextAccessor httpContextAccessor)
    {
        _flowManager = flowManager;
        _uow = uow;
        _userManager = userManager;
        _themeManager = themeManager;
        _environment = environment;
        _hubContext = hubContext;
        _httpContextAccessor = httpContextAccessor;
    }

    private IFlowViewModel CreateViewModel(int? id, Participation participation)
    {
        if (id == null)
        {
            return null;
        }

        FlowNode node = _flowManager.GetFlowNode((int)id);

        switch (node)
        {
            case Information informationNode:
                return new InformationViewModel(informationNode, "Verkiezingen", participation);
            case Question questionNode:
                // Load associated answer nodes for question node
                questionNode = _flowManager.GetQuestion(questionNode.Id);

                if (questionNode.Type == QuestionType.Range)
                {
                    // If the question is a range, calculate the min and max values
                    int minValue = 0;
                    int maxValue = 0;
                    bool isFirstValue = true;

                    foreach (var answer in questionNode.GetAnswerNodes()!)
                    {
                        if (int.TryParse(answer.GetText(), out int value))
                        {
                            if (isFirstValue)
                            {
                                minValue = value;
                                maxValue = value;
                                isFirstValue = false;
                            }
                            else
                            {
                                if (value > maxValue)
                                {
                                    maxValue = value;
                                }
                                else if (value < minValue)
                                {
                                    minValue = value;
                                }
                            }
                        }
                    }

                    return new QuestionViewModel(questionNode, participation)
                    {
                        MinValue = minValue,
                        MaxValue = maxValue
                    };
                }

                return new QuestionViewModel(questionNode, participation);
            default:
                return null;
        }
    }

    [HttpGet]
    public IActionResult Index(int flowId)
    {
        Participation participation = new Participation();
        _uow.BeginTransaction();
        _flowManager.AddParticipation(participation);
        _uow.Commit();
        var viewModel =
            CreateViewModel(flowId, participation);

        if (viewModel == null)
        {
            return NotFound();
        }

        ViewBag.QrcodePrivacy = GenerateQrCode(Url.Action("Privacy", "Home", null, Request.Scheme, Request.Host.Value));

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult FlowNodeView(int answerOptionId, int participationId, int nodeId, string selectedAnswers)
    {
        var kioskmode = true; //toggle kiosk mode
        ViewBag.kioskMode = kioskmode;
        
        
        if (answerOptionId == 0)
        {
            // If the answerOptionId is 0, there was no previous answer so this is the start
            return HandleZeroAnswerOptionId(nodeId, participationId);
        }


        if (_flowManager.GetFlowNode(nodeId) is Question)
        {
            if (answerOptionId == -1)
            {
                // If the answerOptionId is -1, the user has selected multiple answers
                return HandleMinusOneAnswerOptionId(participationId, nodeId, selectedAnswers);
            }

            // Get the next node based on the answerOptionId
            var nextNode = _flowManager.GetAnswerOption(answerOptionId).NextNodeId;

            // If there is no next node, redirect to the end page
            if (nextNode == null)
            {
                return RedirectToAction("EndPage", new { participationId });
            }

            // If the answerOptionId is positive, the user has selected a single answer
            return HandlePositiveAnswerOptionId(participationId, nodeId, answerOptionId, selectedAnswers);
        }

        if (_flowManager.GetFlowNode(nodeId) is not Information)
        {
            // If the node is not a question or information node, return not found
            return NotFound();
        }
        else
        {
            // If the node is an information node, the answerOptionId is the next node
            return HandleInformationNode(participationId, answerOptionId);
        }
    }

    #region HandleMethods

    private ViewResult HandleZeroAnswerOptionId(int nodeId, int participationId)
    {
        var viewModel = CreateViewModel(nodeId, _flowManager.GetParticipation(participationId));
        return View(viewModel);
    }

    private IActionResult HandleMinusOneAnswerOptionId(int participationId, int nodeId, string selectedAnswers)
    {
        if (string.IsNullOrEmpty(selectedAnswers))
        {
            // Get the current viewModel
            var viewModelsame = CreateViewModel(nodeId, _flowManager.GetParticipation(participationId));
            // Return the View with the current viewModel
            return View(viewModelsame);
        }

        var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationId, nodeId);
        SaveParticipationQuestionAnswer(participationQuestionAnswer);

        var answerOptionIds = ParseSelectedAnswers(selectedAnswers);
        SaveParticipationQuestionAnswerOptions(participationQuestionAnswer, answerOptionIds);

        var majorityOption = GetMajorityAnswerOptions(answerOptionIds);
        var viewModel = CreateViewModel(majorityOption.NextNodeId, _flowManager.GetParticipation(participationId));
        return View(viewModel);
    }

    private ViewResult HandlePositiveAnswerOptionId(int participationId, int nodeId, int answerOptionId,
        string openQuestionAnswer)
    {
        var currentQuestion = _flowManager.GetQuestion(nodeId);

        if (currentQuestion.Type == QuestionType.Open)
        {
            // Create a new ParticipationQuestionAnswer for the open question
            var participationQuestionAnswer =
                CreateParticipationQuestionAnswer(participationId, nodeId, openQuestionAnswer);

            // Save the ParticipationQuestionAnswer
            SaveParticipationQuestionAnswer(participationQuestionAnswer);
            // Create and save the ParticipationQuestionAnswerOption
            var option = CreateParticipationQuestionAnswerOption(answerOptionId, participationQuestionAnswer.Id);
            SaveParticipationQuestionAnswerOption(option);
        }
        else
        {
            // Create a new ParticipationQuestionAnswer for the the other question types
            var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationId, nodeId);

            // Save the ParticipationQuestionAnswer
            SaveParticipationQuestionAnswer(participationQuestionAnswer);
            // Create and save the ParticipationQuestionAnswerOption
            var option = CreateParticipationQuestionAnswerOption(answerOptionId, participationQuestionAnswer.Id);
            SaveParticipationQuestionAnswerOption(option);
        }

        // create the view model for the next node
        var nextNode = _flowManager.GetAnswerOption(answerOptionId).NextNodeId;
        var participation = _flowManager.GetParticipation(participationId);

        var viewModel = CreateViewModel(nextNode, participation);
        return View(viewModel);
    }

    private ViewResult HandleInformationNode(int participationId, int answerOptionId)
    {
        int nextNodeId = answerOptionId;
        var nextNode = _flowManager.GetFlowNode(nextNodeId);
        var viewModel = CreateViewModel(nextNode.Id, _flowManager.GetParticipation(participationId));
        return View(viewModel);
    }

    #endregion

    #region Create/SaveParticipationMethods

    private ParticipationQuestionAnswer CreateParticipationQuestionAnswer(int participationId, int nodeId,
        string openQuestionAnswer = "")
    {
        return new ParticipationQuestionAnswer
        {
            ParticipationId = participationId,
            QuestionId = nodeId,
            OpenQuestionAnswer = openQuestionAnswer
        };
    }

    private void SaveParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _uow.BeginTransaction();
        _flowManager.AddParticipationQuestionAnswer(participationQuestionAnswer);
        _uow.Commit();
    }

    private ParticipationQuestionAnswerOption CreateParticipationQuestionAnswerOption(int answerOptionId,
        int participationQuestionAnswerId)
    {
        return new ParticipationQuestionAnswerOption
        {
            AnswerOptionId = answerOptionId,
            ParticipationQuestionAnswerId = participationQuestionAnswerId
        };
    }

    private void SaveParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption option)
    {
        _uow.BeginTransaction();
        _flowManager.ChangeParticipationQuestionAnswerOption(option);
        _uow.Commit();
    }

    private void SaveParticipationQuestionAnswerOptions(ParticipationQuestionAnswer participationQuestionAnswer,
        List<int> answerOptionIds)
    {
        foreach (var answerOptionId in answerOptionIds)
        {
            var option = CreateParticipationQuestionAnswerOption(answerOptionId, participationQuestionAnswer.Id);
            SaveParticipationQuestionAnswerOption(option);
        }
    }

    #endregion

    #region Parsing and Calculating majority answer

    private List<int> ParseSelectedAnswers(string? selectedAnswers)
    {
        return selectedAnswers?.Split(',').Select(int.Parse).ToList() ?? new List<int>();
    }

    private AnswerOption GetMajorityAnswerOptions(List<int> answerOptionIds)
    {
        return GetMajorityAnswer(_flowManager.GetAllAnswerOptions()
            .Where(option => answerOptionIds.Contains(option.Id))
            .ToList());
    }


    private AnswerOption GetMajorityAnswer(List<AnswerOption> answers)
    {
        // Count occurrences of each answer
        Dictionary<AnswerOption, int> answerCounts = new Dictionary<AnswerOption, int>();
        foreach (AnswerOption answer in answers)
        {
            if (!answerCounts.ContainsKey(answer))
            {
                answerCounts[answer] = 1;
            }
            else
            {
                answerCounts[answer]++;
            }
        }

        // Find the maximum count
        int maxCount = answerCounts.Max(kv => kv.Value);

        // Get all the answers with the maximum count
        List<AnswerOption> maxCountAnswers =
            answerCounts.Where(kv => kv.Value == maxCount).Select(kv => kv.Key).ToList();

        // If there is a tie, randomly select one of the tied answers
        if (maxCountAnswers.Count > 1)
        {
            Random random = new Random();
            int randomIndex = random.Next(maxCountAnswers.Count);
            return maxCountAnswers[randomIndex];
        }

        // If there isn't a tie, return the answer with the maximum count
        return maxCountAnswers.First();
    }

    #endregion

    [HttpGet]
    public IActionResult EndPage(int participationId)
    {
        _uow.BeginTransaction();
        Participation participation = _flowManager.GetParticipation(participationId);
        participation.StopParticipation();
        _flowManager.ChangeParticipation(participation);
        _uow.Commit();

        List<string> url = new List<string>();
        url.Add(GenerateQrCode(Url.Action("CollectEmail", "UserFlow", null, Request.Scheme, Request.Host.Value)));

        return View(url);
    }

    [HttpPost]
    public IActionResult UserInfo(string username, string email, string password)
    {
        return RedirectToAction("Index");
    }

    [HttpGet]
    [Authorize(Roles = "Guide")]
    public IActionResult GuideSelect()
    {
        if (User.Identity.IsAuthenticated)
        {
            Guide guide = _flowManager.GetGuide(_userManager.GetUserId(User));
            if (guide == null)
            {
                return RedirectToAction("Login", "Account");
            }

            SubTheme subtheme = _themeManager.GetSubTheme(guide.SubTheme.Id);
            if (subtheme == null)
            {
                subtheme = new SubTheme("Name",
                    "Description",
                    "Content");
            }

            return View(subtheme);
        }

        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    [Authorize(Roles = "Guide")]
    public IActionResult GuideNotes(int flowId)
    {
        Flow flow = _flowManager.GetFlow(flowId);
        return View(flow);
    }

    [HttpGet]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GuideControl(int? flowId, string flowaction)
    {
        Flow flow;
        if (flowId != null)
        {
            flow = _flowManager.GetFlow((int)flowId);
            switch (flowaction)
            {
                case "start":
                    flow.SetStatus(StatusType.Active);
                    await _hubContext.Clients.All.SendAsync("ReceiveFlowStatus", flowId, "Active");
                    break;
                case "pause":
                    flow.TogglePaused();
                    string newStatus = flow.IsPaused() ? "Paused" : "Active";
                    await _hubContext.Clients.All.SendAsync("ReceiveFlowStatus", flowId, newStatus);
                    break;
                case "stop":
                    flow.SetStatus(StatusType.Inactive);
                    await _hubContext.Clients.All.SendAsync("ReceiveFlowStatus", flowId, "Inactive");
                    _uow.BeginTransaction();
                    _flowManager.ChangeFlow(flow);
                    _uow.Commit();
                    return RedirectToAction("GuideSelect");
                case "nothing":
                    return View(flow);
                default:
                    return NotFound();
            }

            _uow.BeginTransaction();
            _flowManager.ChangeFlow(flow);
            _uow.Commit();
        }
        else
        {
            return NotFound();
        }

        return View(flow);
    }


    [HttpPost]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GuidePostNote(int flowId, int nodeId, string note, string flowaction)
    {
        if (string.IsNullOrEmpty(note))
        {
            return RedirectToAction("GuideNotes", new { flowId });
        }

        _uow.BeginTransaction();

        IdentityUser user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        string userId = user.Id;

        Console.WriteLine("USERID: " + userId);
        _flowManager.AddNote(note, nodeId, userId, user);
        _uow.Commit();
        return RedirectToAction("GuideControl", new { flowId, flowaction });
    }

    [HttpGet]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GuideEditNotes(int? flowId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        List<NoteViewModel> notes = _flowManager.GetAllNotes()
            .Join(_flowManager.GetAllFlowNodes(),
                note => note.FlowNodeId,
                flowNode => flowNode.Id,
                (note, flowNode) => new { Note = note, FlowNode = flowNode })
            .Join(_flowManager.GetAllFlows(),
                noteFlowNode => noteFlowNode.FlowNode.FlowId,
                flow => flow.Id,
                (noteFlowNode, flow) => new { NoteFlowNode = noteFlowNode, Flow = flow })
            .Where(n => n.NoteFlowNode.Note.Guide == (Guide)currentUser
                        && n.Flow.Id == flowId)
            .Select(n => new NoteViewModel
            {
                Note = n.NoteFlowNode.Note,
                FlowNodeName = n.NoteFlowNode.FlowNode is Question q ? q.QuestionName :
                    n.NoteFlowNode.FlowNode is Information i ? i.Text :
                    "Unknown"
            })
            .ToList();
        return View(notes);
    }

    [HttpPost]
    [Authorize(Roles = "Guide")]
    public IActionResult GuideEditNote(int noteId, string note)
    {
        _uow.BeginTransaction();
        _flowManager.ChangeNote(noteId, note);
        _uow.Commit();
        return RedirectToAction("GuideSelect");
    }

    [HttpGet]
    public IActionResult StartFlowGuide()
    {
        List<string> url = new List<string>();
        if (User.Identity.IsAuthenticated && User.IsInRole("Guide"))
        {
            url.Add(GenerateQrCode(Url.Action("GuideSelect", "UserFlow", null, Request.Scheme, Request.Host.Value)));
        }
        else
        {
            url.Add(GenerateQrCode(Url.Action("Login", "Account", new { ReturnUrl = "/UserFlow/GuideSelect" },
                Request.Scheme, Request.Host.Value)));
        }

        return View(url);
    }
    [HttpGet]
    public IActionResult CollectEmail()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CollectEmail(ParticipantEmailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        _uow.BeginTransaction();
        _flowManager.AddParticipantEmail(model.ParticipantId, model.Email);
        _uow.Commit();
        return RedirectToAction("GuideSelect");
    }
    
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public string GenerateQrCode(string inputText)
    {
        if (!string.IsNullOrEmpty(inputText))
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                string path = Path.Combine(_environment.WebRootPath, "GeneratedQrCode");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                int fileNumber = 0;
                string fileName;
                string filePath;

                do
                {
                    fileName = $"qrcode{fileNumber}.png";
                    filePath = Path.Combine(_environment.WebRootPath, "GeneratedQrCode", fileName);
                    fileNumber++;
                } while (System.IO.File.Exists(filePath));

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(inputText, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                var qrCodeImage = qrCode.GetGraphic(20);
                qrCodeImage.SaveAsPng(memoryStream);
                System.IO.File.WriteAllBytes(filePath, memoryStream.ToArray());
                string imageUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/GeneratedQrCode/{fileName}";

                return imageUrl;
            }
        }

        return "";
    }
}