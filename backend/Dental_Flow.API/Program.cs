using Dental_Flow.API.Data;
using Dental_Flow.API.Modules.HakedisAnalytics.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DentalFlowDbContext>(options =>
    options.UseInMemoryDatabase("DentalFlowDb"));

// Modül 2 Servis Kayýtlarý
builder.Services.AddScoped<IHakedisService, HakedisService>();
builder.Services.AddScoped<IReportExportService, ReportExportService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Örnek test verilerini yükle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DentalFlowDbContext>();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();