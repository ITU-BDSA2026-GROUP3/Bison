namespace Bison.infrastructure.DTOs;

public class CommentDto
{
    public string Text { get; set; } = "";

    public string Timestamp { get; set; } = "";

    public string AuthorName { get; set; } = "";

    public int ObservationId { get; set; }
}