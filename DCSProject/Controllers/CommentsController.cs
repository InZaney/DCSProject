using DCSProject.Data;
using DCSProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DCSProject.Controllers;

/// <summary>
/// Create, edit and delete comments.
/// The attribute on the class means every action needs a signed-in user.
/// Who may change WHICH comment is checked inside each action, because hiding a button is not security
/// </summary>
[Authorize]
public class CommentsController : Controller
{
    private readonly DcsDb _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommentsController(DcsDb db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Runs when the "Add a comment" form on a blog post is submitted
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommentViewModel model)
    {
        // The post must exist
        bool postExists = await _db.BlogPosts.AnyAsync(p => p.BlogPostId == model.BlogPostId);

        if (!postExists)
        {
            return NotFound();
        }

        // Too short or too long: go back to the post and show a message
        if (!ModelState.IsValid)
        {
            TempData["CommentError"] = "A comment must be 1 to 1000 characters.";
            return RedirectToAction("Details", "Blog", new { id = model.BlogPostId }, "comments");
        }

        // The author is always the signed-in user. It is never taken from the form
        string? userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        _db.Comments.Add(new Comment
        {
            Content = model.Content.Trim(),
            DatePosted = DateTime.UtcNow,
            BlogPostId = model.BlogPostId,
            UserId = userId
        });

        await _db.SaveChangesAsync();

        return RedirectToAction("Details", "Blog", new { id = model.BlogPostId }, "comments");
    }

    // Shows the Edit form filled in with the comment. Only the person who wrote it may edit it
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        Comment? comment = await _db.Comments.FirstOrDefaultAsync(c => c.CommentId == id);

        if (comment == null)
        {
            return NotFound();
        }

        // Not your comment. Not even Admins may edit someone else's words (they can only delete)
        if (comment.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        return View(new CommentViewModel
        {
            CommentId = comment.CommentId,
            BlogPostId = comment.BlogPostId,
            Content = comment.Content
        });
    }

    // Runs when the Edit form is submitted
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CommentViewModel model)
    {
        // Load the saved comment. The post it belongs to comes from the database, not from the form
        Comment? comment = await _db.Comments.FirstOrDefaultAsync(c => c.CommentId == model.CommentId);

        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string newText = model.Content.Trim();

        // Only mark it as edited if the text really changed
        if (newText != comment.Content)
        {
            comment.Content = newText;
            comment.DateEdited = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Details", "Blog", new { id = comment.BlogPostId }, "comments");
    }

    // Deletes a comment. POST only. The writer can delete their own comment and an Admin can delete anyone's
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        Comment? comment = await _db.Comments.FirstOrDefaultAsync(c => c.CommentId == id);

        if (comment == null)
        {
            return NotFound();
        }

        bool isOwner = comment.UserId == _userManager.GetUserId(User);
        bool isAdmin = User.IsInRole("Admin");

        if (!isOwner && !isAdmin)
        {
            return Forbid();
        }

        int blogPostId = comment.BlogPostId;

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();

        TempData["CommentMessage"] = "Comment deleted.";
        return RedirectToAction("Details", "Blog", new { id = blogPostId }, "comments");
    }
}
