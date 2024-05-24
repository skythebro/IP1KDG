using System.ComponentModel.DataAnnotations;

namespace Phygital.Domain.Flows;

public class UniqueIdentifier
{
    [Key]
    public int Id { get; set; }
    public string Identifier { get; set; }
}