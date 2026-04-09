using Microsoft.EntityFrameworkCore;
using Regular_Api.Models;
using Regular_Api.Repository;

namespace Regular_Api.Repository
{
    public class BeerRepository: IRepository<Beer>
    {
        private readonly StoreContext _DBContext;

        public BeerRepository(StoreContext DataBaseContext){
            _DBContext = DataBaseContext;
        }
        public async Task<IEnumerable<Beer>> Get() {
           return await _DBContext.Beers.ToListAsync();
        }
        
        public async Task<Beer> GetById(int id)
        {
            return await _DBContext.Beers.FindAsync(id);

        }

        public async Task Add(Beer data)
        {
                 await _DBContext.Beers.AddAsync(data); 
        }

        public void Update(Beer data)
        {
           _DBContext.Beers.Attach(data);
           _DBContext.Beers.Entry(data).State = EntityState.Modified;
        }

        public void Delete(Beer beer)
        {
                _DBContext.Beers.Remove(beer);
        }

        public async Task Save()
        {
            await _DBContext.SaveChangesAsync();
        }
        public IEnumerable<Beer> Search(Func<Beer,bool> filter)
        {
            return _DBContext.Beers.Where(filter).ToList();
        }

    }
        

    
}