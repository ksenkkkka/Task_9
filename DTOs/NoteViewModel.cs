using System.ComponentModel.DataAnnotations;
namespace Task_9.DTOs;

public class NoteViewModel
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    public string Content { get; set; } = string.Empty;
}