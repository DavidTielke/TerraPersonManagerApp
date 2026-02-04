using PersonManagerApp.DataClasses;

namespace PersonManagerApp;

public interface IPersonParser
{
    Person ParseFromCsv(string? lines);
}