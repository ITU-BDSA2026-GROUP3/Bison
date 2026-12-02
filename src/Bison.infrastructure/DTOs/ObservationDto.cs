namespace Bison.infrastructure.DTOs;

public class ObservationDto
{
    public int Id { get; set; }

    public string Text { get; set; } = "";

    public string Timestamp { get; set; } = "";
    public byte[] ImgBytes { get; set; } = Array.Empty<byte>();

    public string Licence { get; set; } = "";

    public string AuthorName { get; set; } = "";

    public string AuthorId { get; set; } = "";

    public string TaxonName { get; set; } = "";

    public int TaxonId { get; set; } = -1;
}