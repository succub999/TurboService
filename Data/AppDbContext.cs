using Microsoft.EntityFrameworkCore;
using StudentRecords.Models;

namespace StudentRecords.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Mechanic> Mechanics => Set<Mechanic>();
    public DbSet<Repair> Repairs => Set<Repair>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Repair>()
            .HasIndex(r => new { r.PlateNumber, r.RepairDate })
            .IsUnique();

        modelBuilder.Entity<Repair>()
            .HasOne(r => r.Mechanic)
            .WithMany(m => m.Repairs)
            .HasForeignKey(r => r.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mechanic>().HasData(
            new Mechanic
            {
                Id = 1,
                FullName = "Олександр Коваленко",
                Qualification = "Майстер з ходової та ТО (4 розряд)",
                Phone = "+380501112233"
            },
            new Mechanic
            {
                Id = 2,
                FullName = "Максим Бондаренко",
                Qualification = "Моторист та ГРМ (5 розряд)",
                Phone = "+380672223344"
            },
            new Mechanic
            {
                Id = 3,
                FullName = "Дмитро Шевченко",
                Qualification = "Автоелектрик та діагност",
                Phone = "+380933334455"
            }
        );

        modelBuilder.Entity<Repair>().HasData(
            new Repair { Id = 1, PlateNumber = "ВМ4821КТ", WorkType = "Заміна масла та фільтрів", RepairDate = new DateTime(2026, 12, 01), Cost = 2450.00m, IsDone = true, MechanicId = 1, Notes = "Планове ТО" },
            new Repair { Id = 2, PlateNumber = "АХ7712ВЕ", WorkType = "Капітальний ремонт двигуна", RepairDate = new DateTime(2026, 12, 02), Cost = 18500.00m, IsDone = true, MechanicId = 2, Notes = "Шліфування ГБЦ" },
            new Repair { Id = 3, PlateNumber = "КА3091МІ", WorkType = "Комп'ютерна діагностика", RepairDate = new DateTime(2026, 12, 03), Cost = 1200.00m, IsDone = true, MechanicId = 3, Notes = null },
            new Repair { Id = 4, PlateNumber = "ВМ9104НО", WorkType = "Ремонт ходової частини", RepairDate = new DateTime(2026, 12, 04), Cost = 11400.00m, IsDone = true, MechanicId = 1, Notes = "Заміна важелів" },
            new Repair { Id = 5, PlateNumber = "СМ5520АР", WorkType = "Заміна ременя ГРМ та помпи", RepairDate = new DateTime(2026, 12, 05), Cost = 8900.00m, IsDone = true, MechanicId = 2, Notes = null },
            new Repair { Id = 6, PlateNumber = "ВМ1468СЕ", WorkType = "Ремонт електрообладнання", RepairDate = new DateTime(2026, 12, 06), Cost = 4600.00m, IsDone = false, MechanicId = 3, Notes = "Генератор" },
            new Repair { Id = 7, PlateNumber = "АІ6639ТК", WorkType = "Ремонт паливної та турбіни", RepairDate = new DateTime(2026, 12, 07), Cost = 23750.50m, IsDone = false, MechanicId = 2, Notes = "Перевірка на стенді" },
            new Repair { Id = 8, PlateNumber = "ВК2045ВХ", WorkType = "Заміна масла та фільтрів", RepairDate = new DateTime(2026, 12, 08), Cost = 2800.00m, IsDone = true, MechanicId = 1, Notes = null },
            new Repair { Id = 9, PlateNumber = "АМ8310ЕН", WorkType = "Ремонт ходової частини", RepairDate = new DateTime(2026, 12, 09), Cost = 7350.00m, IsDone = false, MechanicId = 1, Notes = "Сайлентблоки" },
            new Repair { Id = 10, PlateNumber = "ВС5902ОТ", WorkType = "Комп'ютерна діагностика", RepairDate = new DateTime(2026, 12, 10), Cost = 1500.00m, IsDone = true, MechanicId = 3, Notes = "Скидання помилок" }
        );
    }
}