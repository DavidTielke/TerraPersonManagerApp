using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;
using Moq;
using PersonManagerApp;
using PersonManagerApp.DataClasses;

namespace UnitTests
{
    public class PersonRepositoryTests
    {
        private readonly PersonRepository _sutRepo;
        private readonly PersonParser _sutPaser;

        private readonly Mock<IFileReader> _readerMock;

        public PersonRepositoryTests()
        {
            _readerMock = new Mock<IFileReader>();
            _sutPaser = new PersonParser();

            _sutRepo = new PersonRepository(_sutPaser, _readerMock.Object);
        }

        [Fact]
        [Trait("Category", "0-IT")]
        public void Query_ZeroLinesFromReader_EmptyCollection()
        {
            _readerMock
                .Setup(m => m.ReadFromFile(It.IsAny<string>()))
                .Returns(new List<string> { });

            var result = _sutRepo.Query().ToList();

            result
                .Should()
                .HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-IT")]
        public void Query_OneValidLine_OnePersonRetruned()
        {
            _readerMock
                .Setup(m => m.ReadFromFile(It.IsAny<string>()))
                .Returns(new List<string> { "1,Test,23" });

            var result = _sutRepo.Query().ToList();

            result.Should().HaveCount(1);
            result.First().Id.Should().Be(1);
            result.First().Name.Should().Be("Test");
            result.First().Age.Should().Be(23);
        }
    }
}
