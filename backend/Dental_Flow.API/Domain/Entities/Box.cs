namespace Dental_Flow.API.Domain.Entities;

public class Box
{
    public int Id { get; set; }
    public string BoxNumber { get; set; } = string.Empty; // Örn: "#01", "#04"
    public string CurrentLocation { get; set; } = "Klinik Rafý";
    public List<SubCase> SubCases { get; set; } = new();
}