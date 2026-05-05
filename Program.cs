using Microsoft.EntityFrameworkCore;
using SignalRChats.Hubs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddDbContext<MessagingDbContext>(option =>
{
    if (builder.Configuration["ServerType"] == "SqlServer")
    {
        option.UseSqlServer(builder.Configuration["ServerAddress"]);
    }
    else
    {
        option.UseNpgsql(builder.Configuration["ServerAddress"]);
    }
});

builder.Services.AddCors(option =>
{
    option.AddPolicy("allowAngular", policy =>
    {
        // policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        policy.WithOrigins("https://rahulkumar0509.github.io").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});
 
builder.Services.AddSignalR(options => {
    options.EnableDetailedErrors = true;
});

builder.Services.AddHealthChecks().AddCheck("self", ()=> HealthCheckResult.Healthy());

builder.Services.AddSingleton<IUserIdProvider, EmailAsUserIdProvider>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"], // MUST match the 'iss' in your token
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
        };

        options.Events = new JwtBearerEvents {
            OnMessageReceived = context => {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chat")) {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddDistributedMemoryCache();
// builder.Services.AddStackExchangeRedisCache(option =>
// {
//     option.Configuration = builder.Configuration["Redis"];
// });

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
    app.UseSwagger();
    app.UseSwaggerUI();
// }


app.UseHttpsRedirection();
app.UseCors("allowAngular");
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHub<ChatHub>("/chat");
app.UseAuthentication();
app.UseAuthorization();
app.Run();
