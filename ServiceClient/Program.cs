
using Microsoft.Extensions.DependencyInjection;
using System.IO.Pipelines;
using PersonManagerApp;

namespace ServiceClient
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            ConfigureAppMappings(builder.Services);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

        private static void ConfigureAppMappings(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IPersonDisplayCommands, PersonDisplayCommands>();
            serviceCollection.AddTransient<IPersonManager, PersonManager>();
            serviceCollection.AddTransient<IPersonRepository, PersonRepository>();
            serviceCollection.AddTransient<IFileReader, FileReader>();
            serviceCollection.AddTransient<IPersonParser, PersonParser>();
        }
    }
}
