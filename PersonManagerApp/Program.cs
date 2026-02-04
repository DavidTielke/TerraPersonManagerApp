using Microsoft.Extensions.DependencyInjection;
using PersonManagerApp.DataClasses;

namespace PersonManagerApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddTransient<IPersonDisplayCommands, PersonDisplayCommands>();
            serviceCollection.AddTransient<IPersonManager, PersonManager>();
            serviceCollection.AddTransient<IPersonRepository, PersonRepository>();
            serviceCollection.AddTransient<IFileReader, FileReader>();
            serviceCollection.AddTransient<IPersonParser, PersonParser>();

            var provider = serviceCollection.BuildServiceProvider();

            var displayCommands = provider.GetRequiredService<IPersonDisplayCommands>();

            displayCommands.DisplayAllAdults();
            displayCommands.DisplayAllChildren();
        }
    }
}
