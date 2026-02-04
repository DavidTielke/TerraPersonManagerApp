using PersonManagerApp.DataClasses;

namespace PersonManagerApp
{
    public class PersonParser : IPersonParser
    {
        public Person ParseFromCsv(string? lines)
        {
            if (lines == null)
            {
                throw new ArgumentNullException(nameof(lines));
            }

            if (string.IsNullOrEmpty(lines))
            {
                throw new FormatException("string contains no data");
            }

            if (string.IsNullOrWhiteSpace(lines))
            {
                throw new FormatException("string contains no data");
            }

            var parts = lines.Split(',');

            var notEnoughDataElements = parts.Length < 3;
            if (notEnoughDataElements)
            {
                throw new FormatException("Not enough data in csv string");
            }

            var tooMuchDataElements = parts.Length > 3;
            if (tooMuchDataElements)
            {
                throw new FormatException("to much data in csv string");
            }

            if (!int.TryParse(parts[0], out int id))
            {
                throw new FormatException("ID need to be a number");
            }

            var name = parts[1];
            if (name == string.Empty)
            {
                throw new FormatException("Name cant be empty");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new FormatException("Name cant be blank");
            }

            if (!int.TryParse(parts[2], out int age))
            {
                throw new FormatException("Age needs to be a number");
            }

            return new Person
            {
                Id = id,
                Name = name,
                Age = age,
            };
        }
    }
}