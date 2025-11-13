using UNKNOWN_BLOGS.Models;

namespace UNKNOWN_BLOGS.Services
{
    public interface ICommentService
    {
        Task CreateAsync(Comment comment);
    }
}
