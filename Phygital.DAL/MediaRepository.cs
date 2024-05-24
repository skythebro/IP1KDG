using Phygital.DAL.EF;
using Phygital.Domain.Util;

namespace Phygital.DAL;

public class MediaRepository : IMediaRepository
{
    private readonly FlowDbContext _context;
    public void CreateMedia(Media media)
    {
        _context.MediaDb.Add(media);
        _context.SaveChanges();
    }
}