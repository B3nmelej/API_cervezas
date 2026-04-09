
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Regular_Api.Dto;
using Regular_Api.Models;
using Regular_Api.Repository;


namespace Regular_Api.Services
{
    
    public class DBBeerService : IDBCommonService<BeerDto, BeerInsertDto, BeerUpdateDto>
     {
        private IRepository<Beer> _DBRepository;
        private IMapper _mapper;
         public List<string> Errors {get;}

        public DBBeerService(IRepository<Beer> Repository, IMapper mapper)
        {
            _DBRepository= Repository;
            _mapper = mapper;
            Errors = new List<string>();
        }

       
        
        public async Task<IEnumerable<BeerDto>> GetAll()
        {
            var beers = await _DBRepository.Get();
            
            return beers.Select( b => _mapper.Map<BeerDto>(b));
        }

        public async Task<BeerDto?> GetById(int id)
        {
            var beerSearch = await _DBRepository.GetById(id);
            
            if (beerSearch == null) return null;
            

            var beerDto = _mapper.Map<BeerDto>(beerSearch);

            return beerDto;

        }

        public async Task<BeerDto> InsertData(BeerInsertDto data)
        {
          
                var NewBeer = _mapper.Map<Beer>(data);

                await _DBRepository.Add(NewBeer);

                await _DBRepository.Save();

                return _mapper.Map<BeerDto>(NewBeer); 
        }

        public async Task<BeerDto> UpdateData(int id, BeerUpdateDto data)
        {
            var BeerFind = await _DBRepository.GetById(id);


            if (BeerFind is null) return null;

            BeerFind = _mapper.Map<BeerUpdateDto, Beer>(data, BeerFind);
            
            _DBRepository.Update(BeerFind);
            await _DBRepository.Save();

             return _mapper.Map<BeerDto>(BeerFind);
        }

        public async Task DeleteData(int id)
        {
            var BeerFind = await _DBRepository.GetById(id);

            if (BeerFind != null)
            {
                _DBRepository.Delete(BeerFind);
                await _DBRepository.Save();
            }

        }
        public bool Validate(BeerInsertDto dto)
        {
            if (_DBRepository.Search( b => b.Name == dto.Name).Count() > 0)
            {
                Errors.Add("No se puede Agregar una Cerveza con un Nombre Ya existente");
                return false;
            }
            return true;
        }
        public bool Validate(BeerUpdateDto dto)
        {
            if (_DBRepository.Search( b => b.Name == dto.Name).Count() > 1)
            {
                Errors.Add("No se puede Agregar una Cerveza con un Nombre Ya existente");
                return false;
            }
            return true;
            
        }

    }
    
     
}