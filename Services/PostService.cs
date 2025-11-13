using Microsoft.EntityFrameworkCore;
using UNKNOWN_BLOGS.Data;
using UNKNOWN_BLOGS.Models;

namespace UNKNOWN_BLOGS.Services
{
    public class PostService : IPostService
    {
        private readonly AppDbContext _context;
        public PostService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Post>> GetAllAsync() =>
            await _context.Posts.Include(p => p.Comments).OrderByDescending(p => p.CreatedAt).ToListAsync();

        public async Task<Post?> GetByIdAsync(int id) =>
            await _context.Posts.Include(p => p.Comments).FirstOrDefaultAsync(p => p.Id == id);

        public async Task CreateAsync(Post post)
        {
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
        }
    }
}
