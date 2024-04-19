using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DAL.EF;

// Back to IdentityDbContext when we need to use users
public class FlowDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<FlowNode> flowNodeDb { get; set; }
    public DbSet<AnswerOption> answerOptionDb { get; set; }
    public DbSet<Question> questionDb { get; set; }
    public DbSet<Participation> participationDb { get; set; }
    public DbSet<ParticipationQuestionAnswer> ParticipationQuestionAnswerDb { get; set; }
    public DbSet<ParticipationQuestionAnswerOption> ParticipationQuestionAnswerOptionDb { get; set; }
    public DbSet<Information> informationDb { get; set; }
    public DbSet<Guide> Guides { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<PlatformManager> PlatformManagers { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Todo: edit this to point to your own database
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        #region Accounts

        modelBuilder.Entity<IdentityUser>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.Email);
        });

        modelBuilder.Entity<Guide>(entity => { entity.HasBaseType<IdentityUser>(); });
        modelBuilder.Entity<Manager>(entity => { entity.HasBaseType<IdentityUser>(); });
        modelBuilder.Entity<PlatformManager>(entity => { entity.HasBaseType<IdentityUser>(); });
        modelBuilder.Entity<User>(entity => { entity.HasBaseType<IdentityUser>(); });
        
        modelBuilder.Entity<Guide>().ToTable("Guide");
        modelBuilder.Entity<Guide>().HasIndex(g => g.Id).IsUnique();
        modelBuilder.Entity<Manager>().ToTable("Manager");
        modelBuilder.Entity<Manager>().HasIndex(m => m.Id).IsUnique();
        modelBuilder.Entity<PlatformManager>().ToTable("PlatformManager");
        modelBuilder.Entity<PlatformManager>().HasIndex(pm => (pm).Id).IsUnique();
        modelBuilder.Entity<User>().ToTable("User");
        modelBuilder.Entity<User>().HasIndex(u => u.Id).IsUnique();
        
        #endregion
        
        #region IflowNode

        modelBuilder.Entity<FlowNode>()
            .ToTable("tblFlowNodes")
            .HasKey(f => f._id);
        modelBuilder.Entity<FlowNode>().Property(f => f._active).IsRequired();

        #endregion

        #region Question

        modelBuilder.Entity<Question>()
            .ToTable("tblQuestions").HasBaseType<FlowNode>();
        modelBuilder.Entity<Question>().Property(q => q._active);
        modelBuilder.Entity<Question>().Property(q => q._question);
        modelBuilder.Entity<Question>().Property(q => q._type);
        modelBuilder.Entity<Question>().HasMany(q => q._answerNodes);
        modelBuilder.Entity<Question>()
            .HasMany(q => q._answerNodes)
            .WithOne()
            .HasForeignKey(a => a.Question_id);

        #endregion

        #region AnswerOption

        modelBuilder.Entity<AnswerOption>()
            .ToTable("tblAnswerOptions")
            .HasKey(a => a._id);
        modelBuilder.Entity<AnswerOption>().Property(a => a._text)
            .HasMaxLength(100);
        modelBuilder.Entity<AnswerOption>()
            .HasOne(a => a._nextNode)
            .WithMany()
            .HasForeignKey(a => a.NextNodeId);
        
        #endregion

        #region Information

        modelBuilder.Entity<Information>()
            .ToTable("tblInformation").HasBaseType<FlowNode>();
        modelBuilder.Entity<Information>().Property(i => i._active);
        modelBuilder.Entity<Information>().Property(i => i._text)
            .HasMaxLength(100);
        modelBuilder.Entity<Information>()
            .HasOne(i => i._nextNode)
            .WithMany()
            .HasForeignKey(i => i.NextNodeId);

        #endregion
        
        #region Participation

        
        modelBuilder.Entity<Participation>(entity =>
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
        
        modelBuilder.Entity<ParticipationQuestionAnswer>(entity =>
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

        modelBuilder.Entity<ParticipationQuestionAnswerOption>().ToTable("tblParticipationQuestionAnswerOption");
        modelBuilder.Entity<ParticipationQuestionAnswerOption>().HasKey(pqao => pqao._id);
        
        #endregion

    }
}