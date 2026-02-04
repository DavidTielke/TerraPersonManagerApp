using System;
using System.Collections.Generic;
using System.Text;
using PersonManagerApp;
using PersonManagerApp.DataClasses;

namespace UnitTests.Stubs
{
    internal class PersonRepositoryStub : IPersonRepository
    {
        public List<Person> PersonsToReturn { get; set; }
        public Type QueryCallExceptionType { get; set; }
        public bool QueryWasCalled { get; set; }

        public PersonRepositoryStub()
        {
            PersonsToReturn = new List<Person>();
        }

        public IQueryable<Person> Query()
        {
            QueryWasCalled = true;

            if (QueryCallExceptionType != null)
            {
                throw (Exception)Activator.CreateInstance(QueryCallExceptionType);
            }

            return PersonsToReturn.AsQueryable();
        }
    }
}
