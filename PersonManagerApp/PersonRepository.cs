using PersonManagerApp.DataClasses;

namespace PersonManagerApp;

public class PersonRepository : IPersonRepository
{
    private readonly IPersonParser _parser;
    private readonly IFileReader _reader;

    public PersonRepository(IPersonParser parser, IFileReader reader)
    {
        _parser = parser;
        _reader = reader;
    }

    public IQueryable<Person> Query()
    {
        var lines = _reader.ReadFromFile("data.csv");
        var persons = lines.Select(_parser.ParseFromCsv);
        return persons.AsQueryable();
    }
}