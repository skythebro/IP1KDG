using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public class UserRepository: IUserRepository
{
    private readonly FlowDbContext _dbContext;
    
    public UserRepository(FlowDbContext context)
    {
        _dbContext = context;
    }
    public IEnumerable<Guide> ReadGuideNotLinkedToSubplatform(int subplatformId, int subThemeId)
    {    
        return _dbContext.Guides
            .Where(guide => guide.SubPlatformId == subplatformId && 
                            !_dbContext.GuideSubThemes.Any(gst => gst.GuideId == guide.Id && gst.SubThemeId == subThemeId))
            .ToList();
    }

    public IEnumerable<Guide> ReadGuideLinkedToSubplatform(int subplatformId, int subThemeId)
    {
        // Get the guides that are linked to the subtheme and are from the same subplatform
        return _dbContext.GuideSubThemes
            .Where(gst => gst.SubThemeId == subThemeId)
            .Select(gst => gst.Guide)
            .Where(guide => guide.SubPlatformId == subplatformId)
            .ToList();
    }

    public void CreateGuideSubTheme(GuideSubTheme gst)
    {
        _dbContext.GuideSubThemes.Add(gst);
        _dbContext.SaveChanges();
    }

    public void DeleteGuideSubTheme(string guideId, int subThemeId)
    {
        // Find the GuideSubTheme object in the database
        var guideSubTheme = _dbContext.GuideSubThemes.FirstOrDefault(gst => gst.GuideId == guideId && gst.SubThemeId == subThemeId);

        if (guideSubTheme != null)
        {
            // Remove the GuideSubTheme from the database
            _dbContext.GuideSubThemes.Remove(guideSubTheme);

            // Save changes to the database
            _dbContext.SaveChanges();
        }
    }
}