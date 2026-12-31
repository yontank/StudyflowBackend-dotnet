using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Amazon.S3;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using Studyflow.Auth;
using Studyflow.Endpoints;
using Studyflow.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "Cors Policy",
                      policy =>
                      {
                          policy.WithOrigins(origins).AllowCredentials().AllowAnyHeader().AllowAnyMethod();
                      });
});
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddScoped(_ => new FsrsSharp.Scheduler());
builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
    builder.Configuration["S3:AccessKey"],
    builder.Configuration["S3:SecretKey"],
    new AmazonS3Config
    {
        ServiceURL = builder.Configuration["S3:EndpointUrl"],
        ForcePathStyle = true,
    }
));

builder
    .Services.AddAuthorizationBuilder()
    .AddPolicy("superuser", policy => policy.RequireRole("superuser"));
builder
    .Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => o.EventsType = typeof(CookiePrincipalValidator))
    .AddGoogle(googleOptions =>
    {
        googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]
            ?? throw new InvalidOperationException("Client ID not set");
        googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]
            ?? throw new InvalidOperationException("Secret ID Not set");
        googleOptions.Events.OnRemoteFailure = (ctx) =>
        {
            var message = ctx.Failure is AuthenticationFailureException f
                ? f.Message
                : "Login failed";
            ctx.Response.Redirect(
                $"http://localhost:5173/login?error={Uri.EscapeDataString(message)}"
            );
            ctx.HandleResponse(); // "I've answered this request, don't throw"
            return Task.CompletedTask;
        };
        googleOptions.Events.OnCreatingTicket = async (ctx) =>
        {
            if (!(ctx.User.TryGetProperty("email_verified", out var v) && v.GetBoolean()))
            {
                throw new AuthenticationFailureException("email is not verified");
            }

            var db = ctx.HttpContext.RequestServices.GetRequiredService<StudyflowContext>();

            var googleSub = ctx.User.GetString("sub")
                ?? throw new InvalidOperationException("sub not found in idinfo");
            var Email = ctx.User.GetString("email")
                ?? throw new InvalidOperationException("Email not found in idinfo");
            var FullName = ctx.User.GetString("given_name") ?? Email.Split("@")[0];
            var Picture = ctx.User.GetString("picture");

            var db_user = await db.Users.FirstOrDefaultAsync(u => u.googleSub == googleSub);

            if (db_user is null)
            {
                var user = new Users
                {
                    Email = Email,
                    FullName = FullName,
                    Picture = Picture,
                    googleSub = googleSub,
                };
                await db.Users.AddAsync(user);
                await db.SaveChangesAsync();
                db_user = user;
            }

            if (!db_user.IsActive)
            {
                throw new AuthenticationFailureException("User is Inactive");
            }
            ctx.Identity?.AddClaim(new Claim("user_id", db_user.Id.ToString()));

            if (db_user.isSuperuser)
            {
                ctx.Identity?.AddClaim(new Claim(ClaimTypes.Role, "superuser"));
            }
        };
    });
builder.Services.AddScoped<CookiePrincipalValidator>();

// Postgres enum labels match the C# names exactly, so don't let Npgsql snake_case them
var enumNames = new NpgsqlNullNameTranslator();
builder.Services.AddDbContext<StudyflowContext>(options =>
    options
        .UseNpgsql(
            builder.Configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Connection String data doesn't exist"),
            npgsql =>
                npgsql
                    .MapEnum<Semester>("semester", nameTranslator: enumNames)
                    .MapEnum<State>("state", nameTranslator: enumNames)
                    .MapEnum<Rating>("rating", nameTranslator: enumNames)
        )
        .UseSnakeCaseNamingConvention()
);

var app = builder.Build();

app.UseCors("Cors Policy");
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var proxy = app.MapGroup("/api/v1").RequireAuthorization().DisableCookieRedirect();
CourseEndpoints.Map(proxy);
Account.Map(proxy);
UserEndpoints.Map(proxy);
QuestionsEndpoint.Map(proxy);
UtilsEndpoints.Map(proxy);

app.UseHttpsRedirection();

app.Run();
