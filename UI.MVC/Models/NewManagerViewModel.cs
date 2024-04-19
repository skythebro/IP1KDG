using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class NewManagerViewModel
{
    [Required]
    public string name;
    [Required]
    public string mail;
}