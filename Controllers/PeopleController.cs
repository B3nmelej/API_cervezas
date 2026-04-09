using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Regular_Api.Services; 

namespace Regular_Api.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]  

public class PeopleController : ControllerBase
{
    private IPeopleService _peopleService;

    public PeopleController(IPeopleService peopleService)
        {
            _peopleService = peopleService;
        }
    [HttpGet("all")]
    public List<People> GetPeople() => Repository.People;

    [HttpGet("{id}")]
    public ActionResult<People> Get(int id)
    {
        var response = Repository.People.FirstOrDefault(p => p.Id == id);
        if (response is null)
        {
            return NotFound(); 
        }
        return Ok(response);
    }

    [HttpGet("search/{search}")]
    public List<People> Get(string search) => Repository.People.Where(p => p.Name != null && p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
    
    [HttpPost]
    public IActionResult Add(People people)
    {
        if (!_peopleService.Validate(people))
        {
            return BadRequest();
        }
        Repository.People.Add(people);
        return NoContent();
    }
}
public class Repository
{
    public static List<People> People = new List<People>
    {
       new People()
       {
           Id = 1, Name= "Pedro", Birthdate = new DateTime(1990, 12, 3)
       },
       new People()
       {
           Id = 2, Name= "Daniela", Birthdate = new DateTime(1991, 2, 3)
       },
       new People()
       {
           Id = 3, Name= "Sofia", Birthdate = new DateTime(1995, 6, 3)
       },
       new People()
       {
           Id = 4, Name= "Javiera", Birthdate = new DateTime(1996, 7, 3)
       },
       
    };
}
public class People
{
    public int Id { get; set;}
    public string Name { get; set;}
    public DateTime Birthdate {get; set;}
}

}