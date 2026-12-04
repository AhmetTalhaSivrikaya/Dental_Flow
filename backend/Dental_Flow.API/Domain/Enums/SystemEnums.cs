namespace Dental_Flow.API.Domain.Enums;

public enum UserRoleEnum
{
    Doctor,         // 6 Aktif Hekim
    SeniorAssistant,// Yetki devredilen kýdemli asistan
    Secretary,      // Kurye çýkýþ/giriþ ve WhatsApp manifestosu
    InHouseTech,    // Klinik içi teknisyen
    ExternalLabTech,// Dýþ partner laboratuvar sorumlusu
    Admin           // Kurucu Ortaklar / Yönetici
}

public enum SubCaseStatusEnum
{
    KlinikteOnayli, // Hekim iþ emrini açtý (15 sn altý 'Sýfýr Yazý')
    LabYolunda,     // Sekreter kuryeye teslim etti
    Laboratuvarda,  // Dýþ lab 'Teslim Aldým' onayý verdi (El sýkýþma tamam)
    Uretimde,       // Klinik içi veya dýþ lab üretim aþamasý
    ProvaAsamasi,   // Klinige döndü, hekim kontrolünde
    RevizyonIade,   // Provadan iade (0 TL kuralý tetiklenir)
    Tamamlandi      // Hekim bitim onayý verdi (Hakediþ kesinleþir)
}