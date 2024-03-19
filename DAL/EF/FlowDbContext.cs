using System.Diagnostics;
using System.Text.Json;
using Domain.Flows.FlowComponents;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DAL.EF;
//back to IdentityDbContext when we need to use users
public class FlowDbContext : DbContext
{
    public DbSet<IFlowNode> flowNodeDb { get; set; }
    public DbSet<Answer> answerDb { get; set; }
    public DbSet<Question> questionDb { get; set; }
    public DbSet<Information> informationDb { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            //Todo edit dit naar onze eigen database
            //optionsBuilder.UseNpgsql("Host=localhost;Database=Flow;Username=postgres;Password=postgres");
            optionsBuilder.UseSqlite("Data Source=../../Flow.db");
        }

        optionsBuilder
            .UseLazyLoadingProxies(false)
            .LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public FlowDbContext(DbContextOptions<FlowDbContext> options) : base(options)
    {
        FlowInitializer.Initialize(this, false);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        #region IflowNode

        modelBuilder.Entity<IFlowNode>()
            .ToTable("tblFlowNodes")
            .HasKey(f => f._id);
        modelBuilder.Entity<IFlowNode>().Property(f => f._active);
        modelBuilder.Entity<IFlowNode>()
            .Property(f => f._active).IsRequired();
        modelBuilder.Entity<IFlowNode>()
            .HasDiscriminator<string>("NodeType")
            .HasValue<Question>("Question")
            .HasValue<Information>("Information");
        

        #endregion

        #region Question

        modelBuilder.Entity<Question>()
            .ToTable("tblQuestions");
        modelBuilder.Entity<Question>().Property(q => q._active);
        modelBuilder.Entity<Question>().Property(q => q._question);
        modelBuilder.Entity<Question>().Property(q => q._type);
        modelBuilder.Entity<Question>().Property(q => q._answerNodes);
            //ToDo Here we need to add the conversion for the list of answers

        #endregion

        #region Awnser
        JsonSerializerOptions options = new JsonSerializerOptions();
        modelBuilder.Entity<Answer>()
            .Property(a => a._nextNode)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<IFlowNode>(v, options));
        #endregion

        #region Information

        modelBuilder.Entity<Information>()
            .ToTable("tblInformation");
        modelBuilder.Entity<Information>().Property(i => i._text)
            .HasMaxLength(100);
        modelBuilder.Entity<Information>().Property(i => i._nextNode)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<IFlowNode>(v, options));;
        modelBuilder.Entity<Information>().Property(i => i._active)
            .IsRequired();

        #endregion
    }
}