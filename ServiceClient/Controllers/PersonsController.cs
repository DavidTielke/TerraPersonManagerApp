using Microsoft.AspNetCore.Mvc;
using PersonManagerApp;
using PersonManagerApp.DataClasses;

namespace ServiceClient.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonManager _manager;

        public PersonsController(IPersonManager manager)
        {
            _manager = manager;
        }

        [Route("/Persons/Adults")]
        [HttpGet]
        public IQueryable<Person> GetAllAdults()
        {
            return _manager.GetAllAdults();
        }

        [Route("/Persons/Children")]
        [HttpGet]
        public IQueryable<Person> GetAllChildren()
        {
            return _manager.GetAllChildren();
        }
    }
}
