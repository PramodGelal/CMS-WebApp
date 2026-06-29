using Authentication.Data;
using Authentication.Services;
using Authentication.Services.Account;
using Authentication.Services.Admin;
using Authentication.Services.Agent;
using Authentication.Services.LibraryServices;
using Authentication.Services.StudentServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IEmailSender, EmailSender>();
// Add services to the container.
builder.Services.AddScoped<IAddStudentService, AddStudentService>();

builder.Services.AddScoped<IStaffService, StaffService>();

//Preventing Circular Reference Issues - added by Biggy
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddScoped<IViewService, ViewService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IProfileImage, ProfileImage>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
builder.Services.AddScoped<IUserService, UserService>();

//For Library
builder.Services.AddScoped<ILibraryService, LibraryService>();
builder.Services.AddScoped<INoticeService, NoticeService>();    //for Notice

// SQL AI Agent Services
builder.Services.AddHttpClient<SqlAgentService>();  // HttpClient for Groq API calls
builder.Services.AddScoped<SchemaService>();         // reads DB schema
builder.Services.AddScoped<SqlValidatorService>();   // validates SQL safety
builder.Services.AddScoped<SqlQueryService>();       // executes queries

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
var app = builder.Build();
RotativaConfiguration.Setup(
    app.Environment.ContentRootPath,
    "wwwroot/Rotativa"
);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseDeveloperExceptionPage();
app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Redirect}/{action=Index}/{id?}")
    .WithStaticAssets();
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider;
    await SeedData.Initialize(service);
}

app.Run();
