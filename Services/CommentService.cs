using UNKNOWN_BLOGS.Data;
using UNKNOWN_BLOGS.Models;

namespace UNKNOWN_BLOGS.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;
        public CommentService(AppDbContext context) => _context = context;

        public async Task CreateAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
        }
    }
}
