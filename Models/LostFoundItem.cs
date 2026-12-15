
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models;

public class LostFoundItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Type is required")]
    public string Type { get; set; } = string.Empty;
}
