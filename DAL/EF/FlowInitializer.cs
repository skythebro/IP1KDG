using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace DAL.EF;

public class FlowInitializer
{
    private static bool _isDatabaseCreated = false;
    public static void Initialize(FlowDbContext context,bool recreateDatabase)
    {
        if (_isDatabaseCreated) return;
        if (recreateDatabase)
        {
            context.Database.EnsureDeleted();
        }

        if (context.Database.EnsureCreated())
        {
            //Seed(context); //ToDo eigen database seed ophalen
        }

        _isDatabaseCreated = true;
    }
    private void Seed(FlowDbContext context)
    {
        //Seed code

        
        context.SaveChanges();
        
        context.ChangeTracker.Clear();
    }
    
}