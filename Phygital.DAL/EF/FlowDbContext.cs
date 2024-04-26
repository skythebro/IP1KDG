using System.Diagnostics;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Projects;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Phygital.DAL.EF;

// Back to IdentityDbContext when we need to use users
public class FlowDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Theme> ThemeDB { get; set; }
    public DbSet<SubTheme> subThemeDb { get; set; }
    public DbSet<Flow> flowDb { get; set; }
    public DbSet<FlowNode> flowNodeDb { get; set; }
    public DbSet<AnswerOption> answerOptionDb { get; set; }
    public DbSet<Note> noteDb { get; set; }
    public DbSet<Question> questionDb { get; set; }
    public DbSet<Participation> participationDb { get; set; }
    public DbSet<ParticipationQuestionAnswer> ParticipationQuestionAnswerDb { get; set; }
    public DbSet<ParticipationQuestionAnswerOption> ParticipationQuestionAnswerOptionDb { get; set; }
    public DbSet<Information> informationDb { get; set; }
    public DbSet<Guide> Guides { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<PlatformManager> PlatformManagers { get; set; }
    public new DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // optionsBuilder.UseNpgsql("Host=localhost;Database=Flow;Username=postgres;Password=postgres");
            optionsBuilder.UseSqlite("Data Source=../../Flow.db");
        }

        optionsBuilder
            .UseLazyLoadingProxies(false)
            .LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public FlowDbContext(DbContextOptions<FlowDbContext> options) : base(options)
    {
        FlowInitializer.Initialize(this, true); 
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        #region Accounts

        builder.Entity<IdentityUser>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.Email);
        });

        builder.Entity<Guide>(entity => { entity.HasBaseType<IdentityUser>(); });
        builder.Entity<Manager>(entity => { entity.HasBaseType<IdentityUser>(); });
        builder.Entity<PlatformManager>(entity => { entity.HasBaseType<IdentityUser>(); });
        builder.Entity<User>(entity => { entity.HasBaseType<IdentityUser>(); });
        
        builder.Entity<Guide>().ToTable("Guide");
        builder.Entity<Guide>().HasIndex(g => g.Id).IsUnique();
        builder.Entity<Manager>().ToTable("Manager");
        builder.Entity<Manager>().HasIndex(m => m.Id).IsUnique();
        builder.Entity<PlatformManager>().ToTable("PlatformManager");
        builder.Entity<PlatformManager>().HasIndex(pm => (pm).Id).IsUnique();
        builder.Entity<User>().ToTable("User");
        builder.Entity<User>().HasIndex(u => u.Id).IsUnique();
        
        #endregion

        #region Theme

        builder.Entity<Theme>().ToTable("tblThemes").HasKey(t => t._id);
        builder.Entity<Theme>().Property(f => f._name).IsRequired();
        builder.Entity<Theme>().Property(f => f._description).IsRequired();

        builder.Entity<Theme>()
            .HasMany(t => t.SubThemes)
            .WithOne(st => st.Theme)
            .HasForeignKey(st => st.ThemeId);



        #endregion
        
        #region SubTheme

        builder.Entity<SubTheme>()
            .ToTable("tblSubThemes")
            .HasKey(st => st._id);
        builder.Entity<SubTheme>().Property(f => f._name).IsRequired();
        builder.Entity<SubTheme>().Property(f => f._description).IsRequired();
        builder.Entity<SubTheme>().Property(f => f._content).IsRequired();

        #endregion
        
        #region Flow

        builder.Entity<Flow>()
            .ToTable("tblFlows")
            .HasKey(f => f._id);
        builder.Entity<Flow>()
            .HasMany(flow => flow.FlowNodes).WithOne(fn => fn.Flow).HasForeignKey(fn => fn.FlowId);
        builder.Entity<Flow>()
            .HasMany(flow => flow.Participants)
            .WithMany();
        builder.Entity<Flow>().HasOne<SubTheme>().WithMany(st => st.subThemeFlows);
        

        #endregion
        
        #region CircularFlow
        
        builder.Entity<CircularFlow>().HasBaseType<Flow>()
            .ToTable("tblCircularFlows");
        builder.Entity<CircularFlow>().Property(f => f._name).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f._description).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f._createdOn).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f._createdBy).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f._status).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f._paused).IsRequired();
        

        #endregion
        
        #region LinearFlow
        builder.Entity<LinearFlow>().HasBaseType<Flow>()
            .ToTable("tblLinearFlows");
        builder.Entity<LinearFlow>().Property(f => f._name).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f._description).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f._createdOn).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f._createdBy).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f._status).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f._paused).IsRequired();
       
        

        #endregion
        
        #region IflowNode

        builder.Entity<FlowNode>()
            .ToTable("tblFlowNodes")
            .HasKey(f => f._id);
        builder.Entity<FlowNode>().Property(f => f._active).IsRequired();
        builder.Entity<FlowNode>().Property(f => f.Order);

        #endregion

        #region Question

        builder.Entity<Question>()
            .ToTable("tblQuestions").HasBaseType<FlowNode>();
        builder.Entity<Question>().Property(q => q._active);
        builder.Entity<Question>().Property(q => q._question);
        builder.Entity<Question>().Property(q => q._type);
        builder.Entity<Question>().HasMany(q => q._answerNodes);
        builder.Entity<Question>()
            .HasMany(q => q._answerNodes)
            .WithOne()
            .HasForeignKey(a => a.Question_id);

        #endregion

        #region AnswerOption

        builder.Entity<AnswerOption>()
            .ToTable("tblAnswerOptions")
            .HasKey(a => a._id);
        builder.Entity<AnswerOption>().Property(a => a._text)
            .HasMaxLength(100);
        builder.Entity<AnswerOption>()
            .HasOne(a => a._nextNode)
            .WithMany()
            .HasForeignKey(a => a.NextNodeId);
        
        #endregion

        #region Information

        builder.Entity<Information>()
            .ToTable("tblInformation").HasBaseType<FlowNode>();
        builder.Entity<Information>().Property(i => i._active);
        builder.Entity<Information>().Property(i => i._text)
            .HasMaxLength(100);
        builder.Entity<Information>()
            .HasOne(i => i._nextNode)
            .WithMany()
            .HasForeignKey(i => i.NextNodeId);

        #endregion
        
        #region Note

        builder.Entity<Note>()
            .ToTable("tblNotes")
            .HasKey(f => f._id);
        builder.Entity<Note>().Property(n => n._text).IsRequired().HasMaxLength(500);
        builder.Entity<Note>().Property(n => n._time).IsRequired();
        builder.Entity<Note>().HasOne(n => n._flowNode).WithMany().HasForeignKey(k => k.flowNodeId);
        builder.Entity<Note>().HasOne(n => n.guide).WithMany().HasForeignKey(k => k.guideId);

        #endregion
        
        #region Participation

        
        builder.Entity<Participation>(entity =>
        {
            entity.ToTable("tblParticipation");
            entity.HasKey(p => p._id);
            entity.Property(p => p._timeStarted);
            entity.Property(p => p._timeStopped);
            entity.HasMany(p => p._participationQuestionAnswers)
                .WithOne(pqa => pqa.Participation)
                .HasForeignKey(p => p.ParticipationId);
        });

        #endregion
        
        #region ParticipationQuestionAnswer
        
        builder.Entity<ParticipationQuestionAnswer>(entity =>
        {
            entity.HasKey(pqa => pqa._id);
            entity.ToTable("tblParticipationQuestionAnswer");
            entity.Property(pqa => pqa.ParticipationId);
            entity.Property(pqa => pqa.QuestionId);
            entity.Property(pqa => pqa.OpenQuestionAnswer).HasMaxLength(500);
            
            entity.HasOne(pqa => pqa.Question)
                .WithMany()
                .HasForeignKey(pqa => pqa.QuestionId);

            
        });

        #endregion
        
        #region ParticipationQuestionAnswerOption

        builder.Entity<ParticipationQuestionAnswerOption>().ToTable("tblParticipationQuestionAnswerOption");
        builder.Entity<ParticipationQuestionAnswerOption>().HasKey(pqao => pqao._id);
        
        #endregion
        
    }
}