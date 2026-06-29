using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Endpoints;
using Planner.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=planner.db"));

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<ExchangeRateService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme; 
})
.AddCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
    options.CallbackPath = "/signin-google";
    options.Scope.Add("profile");
    options.Scope.Add("email");

    options.Events.OnCreatingTicket = async ctx =>
    {
        var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var googleId = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
        var email = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
        var name = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "";
        var avatar = ctx.Principal?.FindFirst("urn:google:picture")?.Value
                     ?? ctx.Principal?.FindFirst("picture")?.Value;

        var user = await db.Users.FirstOrDefaultAsync(u => u.GoogleId == googleId);
        if (user is null)
        {
            user = new Planner.Server.Models.AppUser
            {
                GoogleId = googleId,
                Email = email,
                Name = name,
                AvatarUrl = avatar
            };
            db.Users.Add(user);
        }
        else
        {
            user.Name = name;
            user.AvatarUrl = avatar;
        }

        await db.SaveChangesAsync();
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
    app.UseWebAssemblyDebugging();
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapMonthEndpoints();
app.MapPaymentEndpoints();
app.MapTemplateEndpoints();
app.MapDateEndpoints();
app.MapTaskEndpoints();
app.MapTransactionEndpoints();
app.MapCategoryEndpoints();
app.MapExchangeRateEndpoints();
app.MapStatsEndpoints();

app.MapFallbackToFile("index.html");

app.Run();
