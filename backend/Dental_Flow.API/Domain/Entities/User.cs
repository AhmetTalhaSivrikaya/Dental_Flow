using Dental_Flow.API.Domain.Enums;

namespace Dental_Flow.API.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public UserRoleEnum Role { get; set; }
    public string ColorCode { get; set; } = "#3B82F6"; // Hekim bazlý renk izolasyonu
    public int? LabId { get; set; } // Dýþ veya iç lab personeli ise baðlý olduðu lab
}