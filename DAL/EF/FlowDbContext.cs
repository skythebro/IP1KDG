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
        var options = new JsonSerializerOptions();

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
        

        // .HasDiscriminator<string>("NodeType")
        // .HasValue<Question>("Question")
        // .HasValue<Information>("Information");

        #endregion

        #region Question

        modelBuilder.Entity<Question>()
            .ToTable("tblQuestions").HasBaseType<IFlowNode>();
        modelBuilder.Entity<Question>().Property(q => q._active);
        modelBuilder.Entity<Question>().Property(q => q._question);
        modelBuilder.Entity<Question>().Property(q => q._type);
        modelBuilder.Entity<Question>().HasMany(q => q._answerNodes);

        #endregion

        #region Awnser

        modelBuilder.Entity<Answer>()
            .ToTable("tblAnswers")
            .HasKey(a => a._id);
        modelBuilder.Entity<Answer>().Property(a => a._text)
            .HasMaxLength(100);
        modelBuilder.Entity<Answer>()
            .Property(a => a._nextNode)
            .HasConversion(
                v => Serialize(v),
                v => DeserializeFlowNode(v, options));

        #endregion

        #region Information

        modelBuilder.Entity<Information>()
            .ToTable("tblInformation").HasBaseType<IFlowNode>();
        modelBuilder.Entity<Information>().Property(i => i._text)
            .HasMaxLength(100);
        modelBuilder.Entity<Information>().Property(i => i._nextNode)
            .HasConversion(
                v => Serialize(v),
                v => DeserializeFlowNode(v, options));
        modelBuilder.Entity<Information>().Property(i => i._active)
            .IsRequired();

        #endregion
    }

    public static string Serialize(IFlowNode flowNode)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string tableName = GetTableName(flowNode.GetType());
        var data = new Dictionary<string, object>
        {
            { "tableName", tableName },
            { "data", flowNode }
        };

        return JsonSerializer.Serialize(data, options);
    }

    private static string GetTableName(Type type)
    {
        return type.Name switch
        {
            "Question" => "tblQuestions",
            "Information" => "tblInformation",
            _ => throw new NotSupportedException($"Unsupported type: {type.Name}")
        };
    }
    private IFlowNode DeserializeFlowNode(string json, JsonSerializerOptions options)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;

        // Get the tableName property from JSON
        if (root.TryGetProperty("tableName", out JsonElement tableNameElement) && tableNameElement.ValueKind == JsonValueKind.String)
        {
            string tableName = tableNameElement.GetString();

            // Determine the type based on the table name
            Type flowNodeType = tableName switch
            {
                "tblQuestions" => typeof(Question),
                "tblInformation" => typeof(Information),
                // Add more cases for other table names if needed
                _ => throw new NotSupportedException($"Unsupported table name: {tableName}")
            };

            // Deserialize the data portion of JSON to the corresponding type of IFlowNode
            string dataJson = root.GetProperty("data").GetRawText();
            return JsonSerializer.Deserialize(dataJson, flowNodeType, options) as IFlowNode;
        }
        else
        {
            throw new JsonException("tableName property not found or not a string.");
        }
    }
}