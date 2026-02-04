namespace PersonManagerApp
{
    public class FileReader : IFileReader
    {
        public IEnumerable<string> ReadFromFile(string filePath)
        {
            return File.ReadAllLines(filePath);
        }
    }
}
