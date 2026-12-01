using DCSProject.Models;
using DCSProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DCSProject.Controllers;

public class BlogController : Controller
{
    private readonly BlogService _blog;
    private readonly UserManager<ApplicationUser> _userManager;

    public BlogController(BlogService blog, UserManager<ApplicationUser> userManager)
    {
        _blog = blog;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // Posts come from the database (newest first). BlogService first checks Discord for new ones if it has been a while
        List<BlogPost> posts = await _blog.GetPostsAsync();

        // Send the list to the view
        return View(posts);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int blogPostId, string? content, int? parentCommentId)
    {
        string? trimmedContent = content?.Trim();
        if (string.IsNullOrEmpty(trimmedContent) || trimmedContent.Length > 1000)
        {
            TempData["CommentError"] = "Comments must contain between 1 and 1000 characters.";
            return RedirectToAction(nameof(Index));
        }

        ApplicationUser? user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (!await _blog.AddCommentAsync(blogPostId, trimmedContent, user, parentCommentId))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCommentHidden(int commentId, bool isHidden)
    {
        if (!await _blog.SetCommentHiddenAsync(commentId, isHidden))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        if (!await _blog.DeleteCommentAsync(commentId))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}