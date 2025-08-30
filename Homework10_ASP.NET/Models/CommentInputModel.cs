using System.ComponentModel.DataAnnotations;

namespace BookStore.Models;

public class CommentInputModel
{
    [Required] public int BookId { get; set; }

    [Required, StringLength(40)]
    public string UserName { get; set; } = "";

    [Required, StringLength(1000)]
    public string Text { get; set; } = "";
}
