using System.Diagnostics;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Phygital.Domain.Platforms;
using Phygital.Domain.Posts;
using Phygital.Domain.Util;

namespace Phygital.DAL.EF;

public class FlowDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Platform> PlatformDb { get; set; }
    public DbSet<SubPlatform> SubPlatformDb { get; set; }
    public DbSet<PlatformStyle> PlatformStyleDb { get; set; }
    public DbSet<Media> MediaDb { get; set; }
    public DbSet<Theme> ThemeDb { get; set; }
    public DbSet<SubTheme> SubThemeDb { get; set; }
    public DbSet<ReactionPost> ReactionPostsDb { get; set; }
    public DbSet<Flow> FlowDb { get; set; }
    public DbSet<FlowNode> FlowNodeDb { get; set; }
    public DbSet<AnswerOption> AnswerOptionDb { get; set; }
    public DbSet<Note> NoteDb { get; set; }
    public DbSet<Question> QuestionDb { get; set; }
    public DbSet<Participation> ParticipationDb { get; set; }
    public DbSet<ParticipationQuestionAnswer> ParticipationQuestionAnswerDb { get; set; }
    public DbSet<ParticipationQuestionAnswerOption> ParticipationQuestionAnswerOptionDb { get; set; }
    public DbSet<Information> InformationDb { get; set; }
    public DbSet<Guide> Guides { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<PlatformManager> PlatformManagers { get; set; }
    public new DbSet<User> Users { get; set; }
    public DbSet<ParticipantEmail> ParticipantEmails { get; set; }
    public DbSet<GuideSubTheme> GuideSubThemes { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // optionsBuilder.UseNpgsql("Host=localhost;Database=Flow;Username=postgres;Password=postgres");
            optionsBuilder.UseSqlite("Data Source=../../Flow.db");
        }
        optionsBuilder.EnableSensitiveDataLogging();
        optionsBuilder
            .UseLazyLoadingProxies(false)
            .LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public FlowDbContext(DbContextOptions<FlowDbContext> options) : base(options)
    {
        FlowInitializer.Initialize(this, false);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        #region Accounts

        builder.Entity<IdentityUser>(entity => { entity.HasIndex(a => a.Email); });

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

        #region Platform

        builder.Entity<Platform>().ToTable("tblPlatforms");
        builder.Entity<Platform>().Property(p => p.Name).HasMaxLength(50);
        builder.Entity<Platform>().Property(p => p.Description).HasMaxLength(100);

        #endregion

        #region SubPlatform

        builder.Entity<SubPlatform>().ToTable("tblSubPlatforms");
        builder.Entity<SubPlatform>().Property(sp => sp.Name).HasMaxLength(50);
        builder.Entity<SubPlatform>().Property(sp => sp.Description).HasMaxLength(100);
        
        builder.Entity<PlatformStyle>().ToTable("tblPlatformStyles");
        builder.Entity<Media>().ToTable("tblMedia");

        #endregion

        #region Theme

        builder.Entity<Theme>().ToTable("tblThemes");
        builder.Entity<Theme>().Property(t => t.Name).HasMaxLength(50);
        builder.Entity<Theme>().Property(t => t.Description).HasMaxLength(100);

        #endregion

        #region SubTheme

        builder.Entity<SubTheme>()
            .ToTable("tblSubThemes");
        builder.Entity<SubTheme>().Property(f => f.Name).HasMaxLength(50);
        builder.Entity<SubTheme>().Property(f => f.Description).HasMaxLength(100);
        builder.Entity<SubTheme>().Property(f => f.Content).HasMaxLength(500);
        
        #endregion

        #region Reaction

        builder.Entity<ReactionPost>().ToTable("tblReactionPost");
        builder.Entity<ReactionPost>().Property(r => r.UserName).HasMaxLength(50);
        builder.Entity<ReactionPost>().Property(r => r.Content).HasMaxLength(500);
        builder.Entity<ReactionPost>().Property(r => r.ImageUrl).HasMaxLength(500);

        #endregion

        #region Flow

        //TODO: aanpassen an dat een flow kan aangemaakt worden en uit de seed verwijderen
        builder.Entity<Flow>()
            .ToTable("tblFlows");
        builder.Entity<Flow>()
            .HasMany(flow => flow.FlowNodes).WithOne(fn => fn.Flow).HasForeignKey(fn => fn.FlowId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Flow>()
            .HasMany(flow => flow.Participants)
            .WithMany();
        builder.Entity<Flow>().HasOne<SubTheme>().WithMany(st => st.subThemeFlows).OnDelete(DeleteBehavior.Cascade);

        #endregion

        #region CircularFlow

        builder.Entity<CircularFlow>().HasBaseType<Flow>()
            .ToTable("tblCircularFlows");
        builder.Entity<CircularFlow>().Property(f => f.Name).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f.Description).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f.CreatedOn).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f.CreatedBy).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f.Status).IsRequired();
        builder.Entity<CircularFlow>().Property(f => f.Paused).IsRequired();

        #endregion

        #region LinearFlow

        builder.Entity<LinearFlow>().HasBaseType<Flow>()
            .ToTable("tblLinearFlows");
        builder.Entity<LinearFlow>().Property(f => f.Name).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f.Description).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f.CreatedOn).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f.CreatedBy).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f.Status).IsRequired();
        builder.Entity<LinearFlow>().Property(f => f.Paused).IsRequired();

        #endregion

        #region IflowNode

        builder.Entity<FlowNode>()
            .ToTable("tblFlowNodes");

        #endregion

        #region Question

        builder.Entity<Question>()
            .ToTable("tblQuestions").HasBaseType<FlowNode>();

        #endregion

        #region AnswerOption

        builder.Entity<AnswerOption>()
            .ToTable("tblAnswerOptions");
        builder.Entity<AnswerOption>().Property(a => a.Text)
            .HasMaxLength(100);

        #endregion

        #region Information

        builder.Entity<Information>()
            .ToTable("tblInformation").HasBaseType<FlowNode>();
        builder.Entity<Information>().Property(i => i.Text)
            .HasMaxLength(100);

        #endregion

        #region Note

        builder.Entity<Note>()
            .ToTable("tblNotes");
        builder.Entity<Note>().Property(n => n.Text).HasMaxLength(500);

        #endregion

        #region Participation

        builder.Entity<Participation>(entity =>
        {
            entity.ToTable("tblParticipation");
            entity.HasMany(p => p.ParticipationQuestionAnswers)
                .WithOne(pqa => pqa.Participation)
                .HasForeignKey(p => p.ParticipationId);
        });

        #endregion

        #region ParticipationQuestionAnswer

        builder.Entity<ParticipationQuestionAnswer>(entity =>
        {
            entity.ToTable("tblParticipationQuestionAnswer");
            entity.Property(pqa => pqa.OpenQuestionAnswer).HasMaxLength(500);

            entity.HasOne(pqa => pqa.Question)
                .WithMany()
                .HasForeignKey(pqa => pqa.QuestionId);
        });

        #endregion

        #region ParticipationQuestionAnswerOption

        builder.Entity<ParticipationQuestionAnswerOption>().ToTable("tblParticipationQuestionAnswerOption");

        #endregion
        
        #region ParticipantEmail
        
        builder.Entity<ParticipantEmail>().ToTable("tblParticipantEmails");
        builder.Entity<ParticipantEmail>().Property(p => p.Id);
        builder.Entity<ParticipantEmail>().Property(p => p.Email).HasMaxLength(100);builder.Entity<ParticipantEmail>()
            .HasOne(pe => pe.SubTheme)
            .WithMany(st => st.ParticipantEmails)
            .HasForeignKey(pe => pe.SubThemeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        #endregion

        #region GuideSubTheme

        builder.Entity<GuideSubTheme>().ToTable("tblGuideSubThemes");

        #endregion
    }
}