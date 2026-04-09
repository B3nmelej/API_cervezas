using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Regular_Api.Services; 

namespace Regular_Api.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]  
    public class RandomController : ControllerBase
    {
        private IRandom _randomServiceSingleton;
        private IRandom _randomServiceScoped;
        private IRandom _randomServiceTransient;

        private IRandom _randomServiceSingleton2;
        private IRandom _randomServiceScoped2;
        private IRandom _randomServiceTransient2;

        public RandomController(
            [FromKeyedServices("keySingleton")] IRandom randomServicesSingleton,
            [FromKeyedServices("keyScoped")] IRandom randomServicesScoped,
            [FromKeyedServices("keyTransient")] IRandom randomServicesTransient,
            [FromKeyedServices("keySingleton")] IRandom randomServicesSingleton2,
            [FromKeyedServices("keyScoped")] IRandom randomServicesScoped2,
            [FromKeyedServices("keyTransient")] IRandom randomServicesTransient2)
        {
            _randomServiceSingleton = randomServicesSingleton;
            _randomServiceScoped = randomServicesScoped;
            _randomServiceTransient = randomServicesTransient;
            _randomServiceSingleton2 = randomServicesSingleton2;
            _randomServiceScoped2 = randomServicesScoped2;
            _randomServiceTransient2 = randomServicesTransient2;
            
        }

        [HttpGet]
        public ActionResult<Dictionary<string, int>> Get()
        {
            var result = new Dictionary<string, int>();

            result.Add("Singleton1", _randomServiceSingleton.Value);
            result.Add("Scoped1", _randomServiceScoped.Value);
            result.Add("Transient1", _randomServiceTransient.Value);
            result.Add("Singleton2", _randomServiceSingleton2.Value);
            result.Add("Scoped2", _randomServiceScoped2.Value);
            result.Add("Transient2", _randomServiceTransient2.Value);

            return result;
        }

    }

}