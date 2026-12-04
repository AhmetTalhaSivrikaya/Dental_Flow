using Dental_Flow.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dental_Flow.API.Data;

public class DentalFlowDbContext : DbContext
{
    public DentalFlowDbContext(DbContextOptions<DentalFlowDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Lab> Labs => Set<Lab>();
    public DbSet<Box> Boxes => Set<Box>();
    public DbSet<SubCase> SubCases => Set<SubCase>();
    public DbSet<MaterialPrice> MaterialPrices => Set<MaterialPrice>();
    public DbSet<HakedisRecord> HakedisRecords => Set<HakedisRecord>();
}