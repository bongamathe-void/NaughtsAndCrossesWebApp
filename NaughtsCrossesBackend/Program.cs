using Microsoft.EntityFrameworkCore;
using NaughtsCrossesBackend.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(
            builder.Configuration.GetSection("EntraId")
        );
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// builder.Services.AddControllersWithViews();
builder.Services.AddDbContextPool<GameContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));//connection string is defined in OnConfiguring method
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapFallbackToFile("index.html");


app.UseRouting();

app.UseAuthorization();
app.MapControllers();
// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}");

app.MigrateDb();

app.Run();
