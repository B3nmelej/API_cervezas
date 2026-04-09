using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Regular_Api.Dto;

namespace Regular_Api.Services
{
    public interface IDBCommonService<T, TI, TU>
    {
        public List<string> Errors{get;}
         Task<IEnumerable<T>> GetAll();

        Task<T> GetById(int id);

        Task<T> InsertData(TI data);

        Task<T> UpdateData(int id, TU data);

        Task DeleteData(int id);

        bool Validate(TI dto );
        bool Validate(TU dto);
    }
}