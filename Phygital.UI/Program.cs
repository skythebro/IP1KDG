using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Phygital.BL;
using Phygital.BL.Managers;
using Phygital.BL.Validation;
using Phygital.DAL;
using Phygital.DAL.EF;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;
using Phygital.UI.Data;
using Phygital.UI.Hubs;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<FlowDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddScoped<IFlowManager, FlowManager>();
builder.Services.AddScoped<IFlowNodeRepository, FlowRepository>();
builder.Services.AddScoped<IThemeManager, ThemeManager>();
builder.Services.AddScoped<IThemeRepository, ThemeRepository>();
builder.Services.AddScoped<IPlatformsManager, PlatformsManager>();
builder.Services.AddScoped<IUsersManager, UsersManager>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<IParticipationManager, ParticipationManager>();
builder.Services.AddScoped<IPlatformRepository, PlatformRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ThemeValidator>();
builder.Services.AddScoped<SubThemeValidator>();
builder.Services.AddScoped<SubPlatformValidator>();

/*builder.Services.AddDbContext<FlowDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));*/
/*builder.Services.AddScoped<IFlowNodeRepository, FlowRepository>();
builder.Services.AddScoped<IFlowManager,FlowManager>();*/


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<FlowDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IUsersManager, UsersManager>();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "Expected";
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.Configure<IdentityOptions>(options => 
    options.ClaimsIdentity.UserIdClaimType = ClaimTypes.NameIdentifier);

builder.Services.AddSignalR();

// options =>
// {
//     options.ClientTimeoutInterval = TimeSpan.FromMinutes(5);
//     options.HandshakeTimeout = TimeSpan.FromMinutes(1);
// }

builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddSingleton<ITokenService, TokenService>();
var app = builder.Build();

app.Lifetime.ApplicationStopping.Register(OnApplicationStopping);


using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<IUsersManager>();
    var DefaultuserManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var flowManager = scope.ServiceProvider.GetRequiredService<IFlowManager>();
    var thememanager = scope.ServiceProvider.GetRequiredService<IThemeManager>();
    var platformManager = scope.ServiceProvider.GetRequiredService<IPlatformsManager>();
    var uow = scope.ServiceProvider.GetRequiredService<UnitOfWork>();
    var dbContext = scope.ServiceProvider.GetRequiredService<FlowDbContext>();

    var subPlatform = platformManager.GetSubPlatform(1);
    
    await userManager.RegisterUser("Guide123", "Guide@123", "Guide123@example.com", "Guide",subPlatform, true);
    
    await userManager.RegisterUser("HeadMan", "Admin123*", "Head.manager@example.com", "PlatformManager", subPlatform,true);
    
    await userManager.RegisterUser("Manager", "Mana123*", "manager@example.com", "Manager", subPlatform,true);
    Guide guide = (Guide)await DefaultuserManager.FindByNameAsync("Guide123");
    SubTheme subTheme = thememanager.GetSubTheme(1);

    uow.BeginTransaction();
    // Create a new instance of the middle table object
    GuideSubTheme guideSubTheme = new GuideSubTheme
    {
        Guide = guide,
        SubTheme = subTheme
    };
    // Add the new object to the DbSet
    dbContext.GuideSubThemes.Add(guideSubTheme);
    uow.Commit();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=UserFlow}/{action=StartFlowGuide}");
app.MapRazorPages();

app.MapHub<FlowHub>("/flowHub");

app.Run();

void OnApplicationStopping()
{
    // Access the wwwroot directory
    var webRootPath = app.Environment.WebRootPath;

    // Construct the path to the GeneratedQrCode folder
    string generatedQrCodePath = Path.Combine(webRootPath, "GeneratedQrCode");

    // Check if the directory exists
    if (Directory.Exists(generatedQrCodePath))
    {
        try
        {
            // Delete the GeneratedQrCode directory and all its contents
            Directory.Delete(generatedQrCodePath, true);
        }
        catch (Exception ex)
        {
            // Handle any errors, e.g., logging
            Console.WriteLine($"Error deleting GeneratedQrCode directory: {ex.Message}");
        }
    }
}