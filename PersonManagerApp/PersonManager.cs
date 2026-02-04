using PersonManagerApp.DataClasses;

namespace PersonManagerApp
{
    public class PersonManager : IPersonManager
    {
        private readonly IPersonRepository _repository;

        public PersonManager(IPersonRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<Person> GetAllAdults()
        {
            try
            {
                var adults = _repository
                    .Query()
                    .Where(p => p.Age >= 18);
                return adults;
            }
            catch (Exception ex)
            {
                throw new FormatException("Error retrieving adults from repository", ex);
            }
        }

        public IQueryable<Person> GetAllChildren()
        {
            try
            {
                var children = _repository
                    .Query()
                    .Where(p => p.Age < 18);
                return children;
            }
            catch (Exception ex)
            {
                throw new FormatException("Error retrieving children from repository", ex);
            }
        }
    }
}
