using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UNKNOWN_BLOGS.Models;
using UNKNOWN_BLOGS.Services;

namespace UNKNOWN_BLOGS.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ICommentService _comments;
        public CommentsController(ICommentService comments) => _comments = comments;

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int postId, string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return RedirectToAction("Index", "Posts");

            var comment = new Comment
            {
                PostId = postId,
                Body = body,
                AuthorName = User.Identity?.Name ?? "Anonymous"
            };

            await _comments.CreateAsync(comment);
            return RedirectToAction("Index", "Posts");
        }
    }
}
