using System;
using BL;
using DAL;
using DAL.EF;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UI.MVC.Data;
using EF_FlowRepository = DAL.EF.FlowRepository;

var builder = WebApplication.CreateBuilder(args);

var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
var dbPort = Environment.GetEnvironmentVariable("DB_PORT");
var dbName = Environment.GetEnvironmentVariable("DB_NAME");
var dbUsername = Environment.GetEnvironmentVariable("DB_USERNAME");
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");

if (string.IsNullOrEmpty(dbHost) || string.IsNullOrEmpty(dbPort) || string.IsNullOrEmpty(dbName) || string.IsNullOrEmpty(dbUsername) || string.IsNullOrEmpty(dbPassword))
{
    throw new InvalidOperationException("One or more required environment variables are missing.");
}

var conn = $"host={dbHost};Port={dbPort};Database={dbName};Username={dbUsername};Password={dbPassword}";



// Add services to the container.
builder.Services.AddDbContext<FlowDbContext>(options => options.UseNpgsql(conn));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(conn));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(conn));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddScoped<IFlowManager,FlowManager>();
builder.Services.AddScoped<IFlowNodeRepository,EF_FlowRepository>();
/*builder.Services.AddDbContext<FlowDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("FlowDatabase")));*/
/*builder.Services.AddScoped<IFlowNodeRepository, FlowRepository>();
builder.Services.AddScoped<IFlowManager,FlowManager>();*/


builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();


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
    pattern: "{controller=UserFlow}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();