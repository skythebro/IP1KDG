using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class NewManagerViewModel
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Mail { get; set; }
}