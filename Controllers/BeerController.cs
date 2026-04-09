using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Regular_Api.Dto;
using Regular_Api.Services;

namespace Regular_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeerController : ControllerBase
    {
        private IValidator<BeerInsertDto> _InsertValidator;
        private IValidator<BeerUpdateDto> _UpdateValidator;
        private readonly IDBCommonService<BeerDto, BeerInsertDto, BeerUpdateDto> _dBBeers;

        public BeerController(
            [FromKeyedServices("KeyBeerService")]IDBCommonService<BeerDto, BeerInsertDto, BeerUpdateDto> dBBeersService, 
            IValidator<BeerInsertDto> insertValidator,
            IValidator<BeerUpdateDto> updateValidator
            )
        {
            _dBBeers = dBBeersService;
            _InsertValidator = insertValidator;
            _UpdateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeerDto>>> GetBeers()
        {
            var result = await _dBBeers.GetAll();
           return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BeerDto>> GetBeer(int id)
        {
            var response = await _dBBeers.GetById(id);

            if(response is not null)
            {
                return Ok(response);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<BeerDto>> AddBeer(BeerInsertDto beer)
        {
            var validationResult = await _InsertValidator.ValidateAsync(beer);

            if (!_dBBeers.Validate(beer))
            {
                return BadRequest(_dBBeers.Errors);
            }

            if(!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var result = await _dBBeers.InsertData(beer);

            return CreatedAtAction(nameof(GetBeer), new {id = result.BeerID}, result);


        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BeerDto>> Update(int id, BeerUpdateDto data)
        {
            var updateValidation = await _UpdateValidator.ValidateAsync(data);

            
            if (!updateValidation.IsValid)
            {
                return BadRequest(updateValidation.Errors);
            };
            
            if (!_dBBeers.Validate(data))
            {
                return BadRequest(_dBBeers.Errors);
            };
            Console.WriteLine($"Intentando modificar la cerveza con ID: {id}"); // Esto saldrá en tu terminal
            var response= await _dBBeers.UpdateData(id, data);

            return NoContent();

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Eraser(int id)
        {
             
             await _dBBeers.DeleteData(id);

             return NoContent();
        }

        
    }
}