using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;
using PersonManagerApp;

namespace UnitTests
{
    public class FileReaderSetup : IDisposable
    {
        public FileReaderSetup()
        {
            File.WriteAllText(FileReaderTests.TEST_FILEPATH,null);
        }

        public void Dispose()
        {
            File.Delete(FileReaderTests.TEST_FILEPATH);
        }
    }


    public class FileReaderTests : IClassFixture<FileReaderSetup>, IDisposable
    {
        public const string TEST_FILEPATH = "test-data.csv";
        private readonly FileReader _sut;

        public FileReaderTests()
        {
            _sut = new FileReader();
        }
        public void Dispose()
        {
            File.WriteAllText(TEST_FILEPATH, null);
        }

        private void Seed(params string[] lines)
        {
            File.WriteAllLines(TEST_FILEPATH, lines);
        }


        [Trait("Category", "T-IT")]
        [Fact]
        public void ReadLines_EmptyFile_EmptyCollection()
        {
            var result = _sut.ReadFromFile(TEST_FILEPATH);

            result
                .Should()
                .HaveCount(0);
        }


        [Trait("Category", "T-IT")]
        [Fact]
        public void ReadLines_OneLine_OneRowReturned()
        {
            Seed("1,Test,23");

            var result = _sut.ReadFromFile(TEST_FILEPATH);

            result
                .Should()
                .HaveCount(1);
        }


        [Trait("Category", "T-IT")]
        [Fact]
        public void ReadLines_TwoLine_TwoRowReturned()
        {
            Seed("1,Test,23", "2,Test,24");

            var result = _sut.ReadFromFile(TEST_FILEPATH);

            result
                .Should()
                .HaveCount(2);
            result
                .First()
                .Should()
                .StartWith("1");
        }

    }
}
