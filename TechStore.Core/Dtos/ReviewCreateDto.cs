namespace TechStore.Core.Dtos;

public class ReviewCreateDto
{
    public string Author { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}