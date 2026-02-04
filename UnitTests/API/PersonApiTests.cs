using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using PersonManagerApp.DataClasses;

namespace UnitTests.API
{


    public class PersonApiTests : IClassFixture<WebApplicationFactory<ServiceClient.Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<ServiceClient.Program> _server;

        public PersonApiTests(WebApplicationFactory<ServiceClient.Program> server)
        {
            _server = server;

            _client = _server.CreateClient();
        }

        private void Seed(params string[] lines)
        {
            File.WriteAllLines("data.csv", lines);
        }

        [Fact]
        public async Task GetAllAdults_OneAdultInStore_OneElementReturned()
        {
            Seed("1,Test1,17","2,Test2,18");

            var response = await _client.GetFromJsonAsync<IEnumerable<Person>>("Persons/Adults");

            response
                .Should()
                .HaveCount(1);
            response.First().Id.Should().Be(2);
            response.First().Name.Should().Be("Test2");
            response.First().Age.Should().Be(18);
        }
    }
}
