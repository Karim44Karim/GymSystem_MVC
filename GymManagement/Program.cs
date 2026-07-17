using AutoMapper;
using GymManagement.BLL;
using GymManagement.BLL.Services.Classes;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.DAL.Data.DataSeeding;
using GymManagement.DAL.Data.DBContexts;
using GymManagement.DAL.Data.Models.Identity;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.PL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<GymDbContext>(options =>
 options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
 );
builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
builder.Services.AddScoped<IMemberService,MemberService>();
builder.Services.AddScoped<IPlanService,PlanService>();
builder.Services.AddScoped<ItrainerService,TrainerService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddAutoMapper(m=>m.AddProfile(new MappingProfile()));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
{
    //config.Password.RequireLowercase = true;  // Default
    //config.Password.RequireUppercase= true;   // Default
    //config.Password.RequiredLength = 6;       // Default

    config.User.RequireUniqueEmail = true;
    config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
    config.Lockout.MaxFailedAccessAttempts = 5;
})
    .AddEntityFrameworkStores<GymDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    //options.LoginPath = "/Account/Login";
    //options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

await app.MigrateAndSeedDataBaseAsync();
// Seed plans data
//using (var scope = app.Services.CreateScope())
{

    //var services = scope.ServiceProvider;
    //var dbContext = services.GetRequiredService<GymDbContext>();

    //GymDbContextSeed.Seed(dbContext);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
