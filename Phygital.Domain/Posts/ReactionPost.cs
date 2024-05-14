using Phygital.Domain.Themes;

namespace Phygital.Domain.Posts;

public class ReactionPost
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Content { get; set; }
    public DateTime Date { get; set; }
    public bool IsIdea { get; set; }
    
    public int SubThemeId { get; set; }
    public SubTheme SubTheme { get; set; }
    public string ImageUrl { get; set; }
}