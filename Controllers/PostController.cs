using Regular_Api.Services;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Regular_Api.Dto;

namespace Regular_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class PostController : ControllerBase
    {
        IPostService _titlesService;


        public PostController(IPostService titleService)
        {
            _titlesService = titleService;
        }

        [HttpGet]
        public async Task<IEnumerable<PostDto>> Get() => await _titlesService.Get();



    }


}

