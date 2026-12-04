namespace Dental_Flow.API.Domain.Entities;

public class MaterialPrice
{
    public int Id { get; set; }
    public string MaterialType { get; set; } = string.Empty; // Örn: "Zirkonyum", "E-Max"
    public int? LabId { get; set; } // Null ise genel tarife, doluysa laboratuvara özel fiyat
    public decimal UnitPrice { get; set; } // Diþ baþý birim fiyat (TL)
}