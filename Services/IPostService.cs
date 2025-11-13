using UNKNOWN_BLOGS.Models;

namespace UNKNOWN_BLOGS.Services
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllAsync();
        Task<Post?> GetByIdAsync(int id);
        Task CreateAsync(Post post);
    }
}
