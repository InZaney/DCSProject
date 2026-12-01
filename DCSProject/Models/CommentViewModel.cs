using System.ComponentModel.DataAnnotations;

namespace DCSProject.Models;

/// <summary>
/// The information typed into the comment forms (new comment and edit comment)
/// </summary>
public class CommentViewModel
{
    /// <summary>
    /// Which comment is being edited. 0 when writing a new comment
    /// </summary>
    public int CommentId { get; set; }

    /// <summary>
    /// Which blog post the comment belongs to
    /// </summary>
    public int BlogPostId { get; set; }

    /// <summary>
    /// The comment text
    /// </summary>
    [Required(ErrorMessage = "Write something before posting")]
    [StringLength(1000, ErrorMessage = "Comments can be up to 1000 characters")]
    [Display(Name = "Comment")]
    public string Content { get; set; } = "";
}
