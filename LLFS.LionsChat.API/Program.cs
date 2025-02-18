using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Data.Repository;
using LLFS.LionsChat.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

const string frontendPolicyName = "AllowFrontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendPolicyName,
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var configuration = builder.Configuration["ConnectionStrings:LionsChatDbConnectionString"];

builder.Services.AddDbContext<LionsChatDbContext>(
dbContextOptions => dbContextOptions.UseNpgsql(configuration)
);

// Add services to the container.
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors(frontendPolicyName);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseSession(); 
app.UseAuthorization();
app.MapControllers();
app.Run();