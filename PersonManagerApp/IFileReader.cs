namespace PersonManagerApp;

public interface IFileReader
{
    IEnumerable<string> ReadFromFile(string filePath);
}