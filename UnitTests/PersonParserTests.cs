using FluentAssertions;
using PersonManagerApp;
using PersonManagerApp.DataClasses;
using Xunit;

namespace UnitTests
{
    public class PersonParserTests
    {
        private readonly PersonParser _sut;

        public PersonParserTests()
        {
            _sut = new PersonParser();
        }
        
        [Fact]
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_ValidString_ReturnsPerson()
        {
            // TC4: 1,Test,23 => Person mit ID 1, Name = Test, Age = 23
            var line = "1,Test,23";

            var result = _sut.ParseFromCsv(line);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Test");
            result.Age.Should().Be(23);
        }

        [Theory]
        [InlineData(null)]
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_NullInput_ThrowsArgumentNullException(string? input)
        {
            // TC1: Null => ArgumentNullException
            Action act = () => _sut.ParseFromCsv(input);

            act.Should().Throw<ArgumentNullException>();
        }

        [Theory]
        [InlineData("", "string contains no data")] // TC2
        [InlineData(" ", "string contains no data")] // TC3
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_EmptyOrBlankInput_ThrowsFormatExceptionWithExpectedMessage(string input, string expectedMessage)
        {
            Action act = () => _sut.ParseFromCsv(input);

            act.Should().Throw<FormatException>().WithMessage(expectedMessage);
        }

        [Theory]
        [InlineData("1", "Not enough data in csv string")] // TC4 (repeated)
        [InlineData("1,Text", "Not enough data in csv string")] // TC5
        [InlineData("1,Test,23,Mehr", "to much data in csv string")] // TC8
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_StructuralErrors_ThrowsFormatExceptionWithExpectedMessage(string input, string expectedMessage)
        {
            Action act = () => _sut.ParseFromCsv(input);
            
            act.Should().Throw<FormatException>().WithMessage(expectedMessage);
        }

        [Theory]
        [InlineData("A,Text,1", "ID need to be a number")] // TC6
        [InlineData("1,Test,A", "Age needs to be a number")] // TC7
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_InvalidDataTypes_ThrowsFormatExceptionWithExpectedMessage(string input, string expectedMessage)
        {
            Action act = () => _sut.ParseFromCsv(input);

            act.Should().Throw<FormatException>().WithMessage(expectedMessage);
        }

        [Theory]
        [InlineData("1,,1", "Name cant be empty")] // TC9
        [InlineData("1, ,1", "Name cant be blank")] // TC10
        [Trait("Category", "0-UT")]
        public void ParseFromCsv_InvalidNameValues_ThrowsFormatExceptionWithExpectedMessage(string input, string expectedMessage)
        {
            Action act = () => _sut.ParseFromCsv(input);

            act.Should().Throw<FormatException>().WithMessage(expectedMessage);
        }
    }
}
