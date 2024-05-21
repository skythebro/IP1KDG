using System.Diagnostics;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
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
    private readonly IEmailSender _emailSender;


    public UserFlowController(IFlowManager flowManager, UnitOfWork uow,
        UserManager<IdentityUser> userManager, IThemeManager themeManager, IWebHostEnvironment environment,
        IHubContext<FlowHub> hubContext, IHttpContextAccessor httpContextAccessor, IEmailSender emailSender)
    {
        _flowManager = flowManager;
        _uow = uow;
        _userManager = userManager;
        _themeManager = themeManager;
        _environment = environment;
        _hubContext = hubContext;
        _httpContextAccessor = httpContextAccessor;
        _emailSender = emailSender;
    }

    private IFlowViewModel CreateViewModel(int? id, List<Participation> participations)
    {
        if (id == null)
        {
            return null;
        }

        FlowNode node = _flowManager.GetFlowNode((int)id);

        switch (node)
        {
            case Information informationNode:
                return new InformationViewModel(informationNode, "Verkiezingen", participations);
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

                    return new QuestionViewModel(questionNode, participations)
                    {
                        MinValue = minValue,
                        MaxValue = maxValue
                    };
                }

                return new QuestionViewModel(questionNode, participations);
            default:
                return null;
        }
    }

    [HttpGet]
    public IActionResult Index(int flowId)
    {
        Participation participation = new Participation
        {
            FlowId = flowId
        };
        _uow.BeginTransaction();
        _flowManager.AddParticipation(participation);
        _uow.Commit();
        List<Participation> participations = new List<Participation> { participation };

        var viewModel = CreateViewModel(flowId, participations);

        if (viewModel == null)
        {
            return NotFound();
        }

        ViewBag.QrcodePrivacy = GenerateQrCode(Url.Action("Privacy", "Home", null, Request.Scheme, Request.Host.Value));

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult FlowNodeView(int answerOptionId, List<int> participationIds, int nodeId,
        string selectedAnswers, string openQuestionAnswers)
    {
        
        _hubContext.Clients.All.SendAsync("EndQuestion");
        var kioskmode = false; //toggle kiosk mode
        ViewBag.kioskMode = kioskmode;
        
        
        //Console.WriteLine("answerOptionId: " + answerOptionId + " nodeId: " + nodeId + " selectedAnswers: " +
        //                 selectedAnswers + " openQuestionAnswers: " + openQuestionAnswers);
        if (answerOptionId == 0)
        {
            // If the answerOptionId is 0, there was no previous answer so this is the start
            return HandleZeroAnswerOptionId(nodeId, participationIds);
        }


        if (_flowManager.GetFlowNode(nodeId) is Question)
        {
            var answeroption = _flowManager.GetAnswerOption(answerOptionId);

            if (answeroption != null)
            {
                if (answeroption.NextNodeId != null)
                {
                    FlowNode node = _flowManager.GetFlowNode(answeroption.NextNodeId.Value);

                    switch (node)
                    {
                        case Information informationNode:
                            break;
                        case Question questionNode:
                            if (questionNode.Type == QuestionType.Open)
                            {
                                _hubContext.Clients.All.SendAsync("StartQuestion", questionNode);
                                // Generate the QR code URL
                                Console.WriteLine("QuestionId: " + questionNode.Id);
                                ViewBag.QrCodeUrl = GenerateQrCode(Url.Action("UserOpenQuestion", "UserFlow",
                                    new { questionId = questionNode.Id },
                                    Request.Scheme,
                                    Request.Host.Value));
                            }

                            break;
                    }
                }
            }

            if (!openQuestionAnswers.IsNullOrEmpty())
            {
                // If OpenQuestionAnswers is not null or Empty, the users have answered an open question

                if (openQuestionAnswers.EndsWith(";o7;"))
                {
                    openQuestionAnswers.Remove(openQuestionAnswers.Length - 4);
                }
                return HandleMinusOneAnswerOptionId(participationIds, nodeId, selectedAnswers,
                    openQuestionAnswers.Split(";o7;").ToList());
            }
            
            if (!selectedAnswers.IsNullOrEmpty())
            {
                if (answerOptionId == -1)
                {
                    // If the answerOptionId is -1, the user has selected multiple answers on a multiple question node
                    return HandleMinusOneAnswerOptionId(participationIds, nodeId, selectedAnswers);
                }

                if (answeroption != null)
                {
                    if (answeroption.NextNodeId != null)
                    {
                        // otherwise, the multiple users have selected an answer on a single question node
                        return HandleMinusOneAnswerOptionId(participationIds, nodeId, selectedAnswers);
                    }
                }
            }

            Console.WriteLine("OR EVEN HERE");
            // Get the next node based on the answerOptionId
            var nextNode = _flowManager.GetAnswerOption(answerOptionId).NextNodeId;

            // If there is no next node, redirect to the end page
            if (nextNode == null)
            {
                return RedirectToAction("EndPage", new { participationIds });
            }

            // If the answerOptionId is positive, the user has selected a single answer
            // If this statement is reached in non kiosk mode something went wrong. THis is only for kios mode when a single user selects a single answer
            return HandlePositiveAnswerOptionId(participationIds, nodeId, answerOptionId, selectedAnswers);
        }

        if (_flowManager.GetFlowNode(nodeId) is not Information)
        {
            // If the node is not a question or information node, return not found
            return NotFound();
        }
        else
        {
            // If the node is an information node, the answerOptionId is the next node
            return HandleInformationNode(participationIds, answerOptionId);
        }
    }

    #region HandleMethods

    private ViewResult HandleZeroAnswerOptionId(int nodeId, List<int> participationIds)
    {
        var viewModel = CreateViewModel(nodeId,
            _flowManager.GetAllParticipations().Where(p => participationIds.Contains(p.Id)).ToList());


        return View(viewModel);
    }

    private IActionResult HandleMinusOneAnswerOptionId(List<int> participationIds, int nodeId, string selectedAnswers,
        List<string> openQuestionAnswers = null)
    {
        if (string.IsNullOrEmpty(selectedAnswers) && openQuestionAnswers == null)
        {
            // Get the current viewModel
            var viewModelsame = CreateViewModel(nodeId,
                _flowManager.GetAllParticipations().Where(p => participationIds.Contains(p.Id))
                    .ToList()); // Return the View with the current viewModel
            return View(viewModelsame);
        }

        var answerOptionIds = ParseSelectedAnswers(selectedAnswers);

        // Get all the participations
        var allParticipations = _flowManager.GetAllParticipations().ToList();
        _uow.BeginTransaction();
        // Stop the participation for the participants that have left
        foreach (var participation in allParticipations)
        {
            if (!participationIds.Contains(participation.Id))
            {
                participation.StopParticipation();
                _flowManager.ChangeParticipation(participation);
            }
        }

        // Commit the changes to the database
        _uow.Commit();


        // Check if the number of answers is less than the number of participants
        if (answerOptionIds.Count < participationIds.Count)
        {
            // Some participants have left, update the participationIds list
            participationIds = participationIds.Take(answerOptionIds.Count).ToList();
        }
        // Check if the number of answers is more than the number of participants
        else if (answerOptionIds.Count > participationIds.Count)
        {
            // New participants have joined, add them to the participationIds list
            for (int i = participationIds.Count; i < answerOptionIds.Count; i++)
            {
                // Add new participant ID, you need to implement GetNewParticipantId method
                participationIds.Add(GetNewParticipantId());
            }
        }

        // Check if the question is an open question
        if (openQuestionAnswers == null)
        {
            Console.WriteLine("NO OPEN QUESTIONS HERE");
            // if there are more participants then add all of their answers individually to the database
            for (int i = 0; i < answerOptionIds.Count; i++)
            {
                if (participationIds.Count == 1)
                {
                    var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationIds[0], nodeId);
                    SaveParticipationQuestionAnswer(participationQuestionAnswer);

                    SaveParticipationQuestionAnswerOptions(participationQuestionAnswer, answerOptionIds);
                }
                else
                {
                    var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationIds[i], nodeId);
                    SaveParticipationQuestionAnswer(participationQuestionAnswer);
                    var participantsAnswerOptionIds = new List<int> { answerOptionIds[i] };
                    SaveParticipationQuestionAnswerOptions(participationQuestionAnswer, participantsAnswerOptionIds);
                }
            }

            var majorityOption = GetMajorityAnswerOptions(answerOptionIds);

            var viewModel = CreateViewModel(majorityOption.NextNodeId,
                _flowManager.GetAllParticipations().Where(p => participationIds.Contains(p.Id)).ToList());
            return View(viewModel);
        }
        else
        {
            Console.WriteLine("OpenQuestionAnswers: " + openQuestionAnswers);
            // if there are more participants then add all of their answers individually to the database
            for (int i = 0; i < answerOptionIds.Count; i++)
            {
                if (participationIds.Count == 1)
                {
                    var participationQuestionAnswer =
                        CreateParticipationQuestionAnswer(participationIds[0], nodeId, openQuestionAnswers.FirstOrDefault());
                    SaveParticipationQuestionAnswer(participationQuestionAnswer);

                    SaveParticipationQuestionAnswerOptions(participationQuestionAnswer, answerOptionIds);
                }
                else
                {
                    if (i < openQuestionAnswers.Count)
                    {
                        var participationQuestionAnswer =
                            CreateParticipationQuestionAnswer(participationIds[i], nodeId, openQuestionAnswers[i]);
                        SaveParticipationQuestionAnswer(participationQuestionAnswer);
                        var participantsAnswerOptionIds = new List<int> { answerOptionIds[i] };
                        SaveParticipationQuestionAnswerOptions(participationQuestionAnswer,
                            participantsAnswerOptionIds);
                    }
                    else
                    {
                        var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationIds[i], nodeId,
                            "Participant did not answer the question");
                        SaveParticipationQuestionAnswer(participationQuestionAnswer);
                        var participantsAnswerOptionIds = new List<int> { answerOptionIds[i] };
                        SaveParticipationQuestionAnswerOptions(participationQuestionAnswer,
                            participantsAnswerOptionIds);
                    }
                }
            }

            var majorityOption = GetMajorityAnswerOptions(answerOptionIds);

            var viewModel = CreateViewModel(majorityOption.NextNodeId,
                _flowManager.GetAllParticipations().Where(p => participationIds.Contains(p.Id)).ToList());
            return View(viewModel);
        }
    }

    private int GetNewParticipantId()
    {
        // Create a new Participation object
        Participation newParticipation = new Participation();
        // Begin a new transaction
        _uow.BeginTransaction();

        // Add the new Participation to the database
        _flowManager.AddParticipation(newParticipation);

        // Commit the transaction
        _uow.Commit();

        // Return the ID of the new Participation
        return newParticipation.Id;
    }

    private ViewResult HandlePositiveAnswerOptionId(List<int> participationIds, int nodeId, int answerOptionId,
        string openQuestionAnswer)
    {
        var currentQuestion = _flowManager.GetQuestion(nodeId);

        if (currentQuestion.Type == QuestionType.Open)
        {
            // Create a new ParticipationQuestionAnswer for the open question
            var participationQuestionAnswer =
                CreateParticipationQuestionAnswer(participationIds.First(), nodeId, openQuestionAnswer);

            // Save the ParticipationQuestionAnswer
            SaveParticipationQuestionAnswer(participationQuestionAnswer);
            // Create and save the ParticipationQuestionAnswerOption
            var option = CreateParticipationQuestionAnswerOption(answerOptionId, participationQuestionAnswer.Id);
            SaveParticipationQuestionAnswerOption(option);
        }
        else
        {
            // Create a new ParticipationQuestionAnswer for the the other question types
            var participationQuestionAnswer = CreateParticipationQuestionAnswer(participationIds.First(), nodeId);

            // Save the ParticipationQuestionAnswer
            SaveParticipationQuestionAnswer(participationQuestionAnswer);
            // Create and save the ParticipationQuestionAnswerOption
            var option = CreateParticipationQuestionAnswerOption(answerOptionId, participationQuestionAnswer.Id);
            SaveParticipationQuestionAnswerOption(option);
        }

        // create the view model for the next node
        var nextNode = _flowManager.GetAnswerOption(answerOptionId).NextNodeId;
        var participation = _flowManager.GetParticipation(participationIds.First());

        var viewModel = CreateViewModel(nextNode, new List<Participation>() { participation });
        return View(viewModel);
    }

    private ViewResult HandleInformationNode(List<int> participationIds, int answerOptionId)
    {
        int nextNodeId = answerOptionId;
        var nextNode = _flowManager.GetFlowNode(nextNodeId);
        var viewModel = CreateViewModel(nextNode.Id, _flowManager.GetAllParticipations()
            .Where(p => participationIds.Contains(p.Id))
            .ToList());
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
    public IActionResult EndPage(List<int> participationIds)
    {
        _uow.BeginTransaction();
        foreach (var participationId in participationIds)
        {
            Participation participation = _flowManager.GetParticipation(participationId);
            participation.StopParticipation();
            _flowManager.ChangeParticipation(participation);
        }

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


    [HttpGet]
    public IActionResult UserOpenQuestion(int questionId)
    {
        if (questionId == -1)
        {
            return View(new Question());
        }

        Console.WriteLine("QuestionId: " + questionId);
        Question question = _flowManager.GetQuestion(questionId);
        return View(question);
    }

    [HttpPost]
    public async Task SubmitOpenQuestionAnswer(string userAnswer)
    {
        Console.WriteLine("Answer: " + userAnswer);
        // Send the answer to the hub
        await _hubContext.Clients.All.SendAsync("ReceiveAnswer", userAnswer);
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
    
    public async Task<IActionResult> CollectEmail(int subThemeId)
    {
        if (User.Identity.IsAuthenticated)
        {
            var user = await _userManager.GetUserAsync(User);
            var email = await _userManager.GetEmailAsync(user);

            bool subscriptionExists = _flowManager.CheckParticipantEmail(email, subThemeId);
            if (!subscriptionExists)
            {
                _uow.BeginTransaction();
                _flowManager.AddParticipantEmail(email, subThemeId);
                _uow.Commit();
        
                return RedirectToAction("SubTheme","User",  new { id = subThemeId });
            }
            return RedirectToAction("SubTheme","User",  new { id = subThemeId });
        }

        return View(subThemeId);
    }

    [HttpPost]
    public IActionResult CollectEmail(string email, int subThemeId)
    {
        bool subscriptionExists = _flowManager.CheckParticipantEmail(email, subThemeId);
        if (!subscriptionExists)
        {
            _uow.BeginTransaction();
            _flowManager.AddParticipantEmail(email, subThemeId);
            _uow.Commit();
        
            return RedirectToAction("SubTheme", "User",new { id = subThemeId });
        }

        ModelState.AddModelError("", "Subscription already exists for this email and subtheme.");
        return View(subThemeId);
    }

    [Authorize(Roles = "Manager")]
    public IActionResult SendEmail(int id)
    {
        SubTheme subtheme = _themeManager.GetSubTheme(id);
        return View(subtheme);
    }
    
    [Authorize(Roles = "Manager")]
    [HttpPost]
    public IActionResult SendEmail(MailSubViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        var emails = _flowManager.GetParticipantEmailsFromSubTheme(model.SubThemeId);
        
        _emailSender.SendEmailToSubscribersAsync(emails, model.Subject, model.Message);
        return RedirectToAction("Index", "Home");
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