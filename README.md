# 🦷 DentalFlow
**Ordent Diş Polikliniği İçin Klinik İçi İş Akışı, Hibrit Laboratuvar Takibi ve Hakediş Yönetim Sistemi**

> **Ders:** Bilgisayar Mühendisliği — Bitirme Projesi I & II  
> **Kurum:** Kahramanmaraş Sütçü İmam Üniversitesi  
> **Danışman:** Doç. Dr. Yavuz Canbay  

---

## 👥 Proje Ekibi ve Modül Dağılımı

| Modül | Sorumlu | Klasör Yolu (Backend) | Temel Sorumluluklar |
| :--- | :--- | :--- | :--- |
| **Modül 1:** Çekirdek İş Akışı & Klinik | Mustafa Mert Ertit | `Modules/Workflow/` | Kutu (#01-#N) & Sub-Case yönetimi, 6 hekimli renk izolasyonu, el sıkışma durum makinesi |
| **Modül 2:** Hakediş & Analitik Motoru | Ahmet Talha Sivrikaya | `Modules/HakedisAnalytics/` | Otomatik hakediş hesabı, 0 TL revizyon kuralı, Excel/PDF raporlama, Lab performans karnesi |
| **Modül 3:** Teknisyen & Sevkiyat | İbrahim Dağ | `Modules/LabLogistics/` | İç/Dış lab üretim ekranı, günlük WhatsApp manifestosu, kritik sarf stok düşümü |

---

## 📂 Proje Klasör Yapısı

```text
DentalFlow/
├── docs/                              # SRS Ara dönem raporu ve UML diyagramları
├── backend/                           # C# .NET Web API (DentalFlow.sln)
│   ├── DentalFlow.API/
│   │   ├── Domain/                    # ORTAK VERİTABANI MODELLERİ (Entities & Enums)
│   │   ├── Data/                      # Entity Framework Core DbContext & Seed veriler
│   │   └── Modules/                   # Modül bazlı izole servisler ve controller'lar
│   └── DentalFlow.Tests/              # xUnit Birim Testleri
└── frontend/                          # Modern Web Arayüzü (React / HTML-JS)
