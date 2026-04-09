using Regular_Api.Controllers;
using Regular_Api.Services;

namespace Regular_Api.Services
{
    public class PeopleService : IPeopleService
    {
        public bool Validate(People people)
        {
            if (string.IsNullOrEmpty(people.Name))
            {
                return false;
            }
            return true;
        }
    
    }
}