using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models;

public class NoteViewModel
{
    public Note Note { get; set; }
    [Required]
    public string FlowNodeName { get; set; }
}