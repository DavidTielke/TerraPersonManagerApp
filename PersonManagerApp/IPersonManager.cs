using PersonManagerApp.DataClasses;

namespace PersonManagerApp;

public interface IPersonManager
{
    IQueryable<Person> GetAllAdults();
    IQueryable<Person> GetAllChildren();
}