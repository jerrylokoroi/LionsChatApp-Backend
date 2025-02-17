using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Data.Repository;
using LLFS.LionsChat.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.API;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

        var configuration = builder.Configuration["ConnectionStrings:LionsChatDbConnectionString"];

        builder.Services.AddDbContext<LionsChatDbContext>(
        dbContextOptions => dbContextOptions.UseNpgsql(configuration)
        );

        // Add services to the container.
		builder.Services.AddScoped<IUserRepository, UserRepository>();

		builder.Services.AddControllers();
		// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		app.UseHttpsRedirection();

		app.UseAuthorization();


		app.MapControllers();

		app.Run();
	}
}
