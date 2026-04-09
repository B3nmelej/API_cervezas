
using Regular_Api.Dto;

namespace Regular_Api.Services
{
    public interface IPostService
    {
        public Task<IEnumerable<PostDto>> Get();
    }
}