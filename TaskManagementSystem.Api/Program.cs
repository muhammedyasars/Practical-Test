using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi.Models;
using TaskManagementSystem.Api.Middleware;
using TaskManagementSystem.Api.Services;
using TaskManagementSystem.Application;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Task Management API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'admin' or 'user' to simulate authentication.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

// Clean Architecture layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Simulation Auth
builder.Services.AddAuthentication("SimulatedAuth")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, Microsoft.AspNetCore.Authentication.HandleDefaultsAuthenticationHandler>("SimulatedAuth", null);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Create database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TaskManagementSystem.Infrastructure.Data.TaskDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Custom Auth Middleware
app.UseMiddleware<AuthSimulationMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Needed for HandleDefaultsAuthenticationHandler which is a dummy handler
namespace Microsoft.AspNetCore.Authentication
{
    public class HandleDefaultsAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public HandleDefaultsAuthenticationHandler(
            Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options,
            Microsoft.Extensions.Logging.ILoggerFactory logger,
            System.Text.Encodings.Web.UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // If the middleware already set the user, return success
            if (Context.User.Identity?.IsAuthenticated == true)
            {
                return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(Context.User, "SimulatedAuth")));
            }
            return Task.FromResult(AuthenticateResult.NoResult());
        }
    }
}
