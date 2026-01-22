using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Data.Repository;
using LLFS.LionsChat.Domain.Contracts;
using System.Text;
using LLFS.LionsChat.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using LLFS.LionsChat.Application.Hubs;
using LLFS.LionsChat.Application.Users.Services;
using FluentValidation;
using LLFS.LionsChat.Application.Chatrooms.Create;
using LLFS.LionsChat.Application.Messages.Create;
using LLFS.LionsChat.Application.Messages.Services;

const string frontendPolicyName = "AllowFrontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddCors(options =>
{
	options.AddPolicy(frontendPolicyName, policy =>
	{
		policy.WithOrigins(
			"https://icy-sea-002ceee03.6.azurestaticapps.net", 
			"http://localhost:5500", 
			"http://127.0.0.1:5500",
			"https://lionschatapp-frontend.vercel.app")
			  .AllowAnyHeader()
			  .AllowAnyMethod()
			  .AllowCredentials();
	});
});

var configuration = builder.Configuration["ConnectionStrings:LionsChatDbConnectionString"];

builder.Services.AddDbContext<LionsChatDbContext>(
dbContextOptions => dbContextOptions.UseNpgsql(configuration)
);

// Add services to the container.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IChatroomRepository, ChatroomRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IChatService, ChatService>();

builder.Services.AddApplication();

builder.Services.AddTransient<IValidator<ChatroomForCreationDto>, CreateChatroomValidator>();
builder.Services.AddTransient<IValidator<CreateMessageCommand>, CreateMessageCommandValidator>();


builder.Services.AddAuthentication("Bearer")
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new()
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
			ValidAudience = builder.Configuration["JwtSettings:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey
			(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured.")))
		};
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chatHub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    }
);

builder.Services.AddAuthorizationBuilder()
	.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();

var app = builder.Build();

app.UseCors(frontendPolicyName);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<LionsChatHub>("/chatHub");

app.Run();
