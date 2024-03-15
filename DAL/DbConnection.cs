using System.Data.Common;
using Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class DbConnection : DbContext
{
    public DbSet<IFlowNode> flowNodes { get; set; }
    public DbSet<Answer> answers { get; set; }
    private static bool ensureDeleted = true;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }
    
    private void Initialize()
    {
        if (ensureDeleted)
        {
            Database.EnsureDeleted();
        }
        Database.EnsureCreated();
    }
}