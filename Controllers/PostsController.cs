using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UNKNOWN_BLOGS.Models;
using UNKNOWN_BLOGS.Services;

namespace UNKNOWN_BLOGS.Controllers
{
    public class PostsController : Controller
    {
        private readonly IPostService _posts;
        public PostsController(IPostService posts) => _posts = posts;

        // Everyone can see posts
        public async Task<IActionResult> Index()
        {
            var posts = await _posts.GetAllAsync();
            return View(posts);
        }

        // Only logged-in users can create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string title, string body)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
                return RedirectToAction(nameof(Index));

            await _posts.CreateAsync(new Post { Title = title, Body = body });
            return RedirectToAction(nameof(Index));
        }
    }
}
