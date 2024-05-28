using Phygital.DAL.EF;

namespace Phygital.BL;

public class UnitOfWork
{
    private readonly FlowDbContext _dbContext;

    public UnitOfWork(FlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public void BeginTransaction()
    {
        _dbContext.Database.BeginTransaction();
    }
    
    public void Commit()
    {
        _dbContext.SaveChanges();
        _dbContext.Database.CommitTransaction();
    }
}