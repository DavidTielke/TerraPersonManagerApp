using PersonManagerApp.DataClasses;

namespace PersonManagerApp;

public interface IPersonRepository
{
    IQueryable<Person> Query();
}