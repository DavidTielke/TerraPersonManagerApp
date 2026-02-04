using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;
using Moq;
using PersonManagerApp;
using PersonManagerApp.DataClasses;

namespace UnitTests
{
    public class PersonManagerTests
    {
        private readonly PersonManager _sut;
        private readonly Mock<IPersonRepository> _repoMock;

        public PersonManagerTests()
        {
            _repoMock = new Mock<IPersonRepository>();
            _sut = new PersonManager(_repoMock.Object);
        }


        [Trait("Category", "0-UT")]
        [Fact]
        public void GetAllAdults_NoPersonInDb_NoAdultReturned()
        {
            _repoMock
                .Setup(r => r.Query())
                .Returns(new List<Person>().AsQueryable());

            var adults = _sut.GetAllAdults();

            adults.Should().HaveCount(0);
        }

        [Trait("Category", "0-UT")]
        [Fact]
        public void GetAllAdults_OneAdultPersonInDb_OneAdultReturned()
        {
            var persons = new List<Person> { new Person(1, "Test", 23) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var adults = _sut.GetAllAdults();

            adults.Should().HaveCount(1);
        }

        [Trait("Category", "0-UT")]
        [Fact]
        public void GetAllAdults_ExceptionFromRepo_FormatExceptionReturned()
        {
            _repoMock
                .Setup(r => r.Query())
                .Throws<ArgumentNullException>();

            _sut.Invoking(sut => sut.GetAllAdults())
                .Should()
                .Throw<FormatException>();
        }

        [Trait("Category", "0-UT")]
        [Fact]
        public void GetAllAdults_NormalCall_RepoWasCalled()
        {
            _repoMock
                .Setup(r => r.Query())
                .Returns(new List<Person>().AsQueryable());

            _sut.GetAllAdults();

            _repoMock.Verify(r => r.Query(), Times.Once);
        }

        [Trait("Category", "0-UT")]
        [Fact]
        public void GetAllAdults_PersonsAged16And17InDb_NoAdultsReturned()
        {
            var persons = new List<Person>
            {
                new Person(1, "Person1", 16),
                new Person(2, "Person2", 17)
            };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var adults = _sut.GetAllAdults();

            adults.Should().HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllAdults_PersonAged18InDb_OneAdultReturned()
        {
            var persons = new List<Person> { new Person(1, "Person1", 18) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var adults = _sut.GetAllAdults();

            adults.Should().HaveCount(1);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllAdults_PersonsAged16And17And18InDb_OneCorrectAdultReturned()
        {
            var persons = new List<Person>
            {
                new Person(1, "Person1", 16),
                new Person(2, "Person2", 17),
                new Person(3, "Person3", 18)
            };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var adults = _sut.GetAllAdults().ToList();

            adults.Should().HaveCount(1);
            adults[0].Age.Should().Be(18);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllAdults_PersonAged17InDb_NoAdultReturned()
        {
            var persons = new List<Person> { new Person(1, "Person1", 17) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var adults = _sut.GetAllAdults();

            adults.Should().HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_NoPersonInDb_NoChildReturned()
        {
            _repoMock
                .Setup(r => r.Query())
                .Returns(new List<Person>().AsQueryable());

            var children = _sut.GetAllChildren();

            children.Should().HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_OneChildPersonInDb_OneChildReturned()
        {
            var persons = new List<Person> { new Person(1, "Test", 15) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var children = _sut.GetAllChildren();

            children.Should().HaveCount(1);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_ExceptionFromRepo_FormatExceptionReturned()
        {
            _repoMock
                .Setup(r => r.Query())
                .Throws<ArgumentNullException>();

            _sut.Invoking(sut => sut.GetAllChildren())
                .Should()
                .Throw<FormatException>();
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_NormalCall_RepoWasCalled()
        {
            _repoMock
                .Setup(r => r.Query())
                .Returns(new List<Person>().AsQueryable());

            _sut.GetAllChildren();

            _repoMock.Verify(r => r.Query(), Times.Once);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_PersonsAged18And19InDb_NoChildrenReturned()
        {
            var persons = new List<Person>
            {
                new Person(1, "Person1", 18),
                new Person(2, "Person2", 19)
            };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var children = _sut.GetAllChildren();

            children.Should().HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_PersonAged18InDb_NoChildReturned()
        {
            var persons = new List<Person> { new Person(1, "Person1", 18) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var children = _sut.GetAllChildren();

            children.Should().HaveCount(0);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_PersonsAged16And17And18InDb_TwoCorrectChildrenReturned()
        {
            var persons = new List<Person>
            {
                new Person(1, "Person1", 16),
                new Person(2, "Person2", 17),
                new Person(3, "Person3", 18)
            };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var children = _sut.GetAllChildren().ToList();

            children.Should().HaveCount(2);
            children.Should().OnlyContain(p => p.Age < 18);
        }

        [Fact]
        [Trait("Category", "0-UT")]
        public void GetAllChildren_PersonAged17InDb_OneChildReturned()
        {
            var persons = new List<Person> { new Person(1, "Person1", 17) };
            _repoMock
                .Setup(r => r.Query())
                .Returns(persons.AsQueryable());

            var children = _sut.GetAllChildren();

            children.Should().HaveCount(1);
        }
    }
}
