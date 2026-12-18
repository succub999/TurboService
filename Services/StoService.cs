using StudentRecords.Models;

namespace StudentRecords.Services;

public class StoService
{
    public List<Mechanic> Mechanics { get; } =
    [
        new() { Id = 1, FullName = "Олександр Коваленко", Qualification = "Майстер з ходової та ТО (4 розряд)", Phone = "+380501112233" },
        new() { Id = 2, FullName = "Максим Бондаренко", Qualification = "Моторист та ГРМ (5 розряд)", Phone = "+380672223344" },
        new() { Id = 3, FullName = "Дмитро Шевченко", Qualification = "Автоелектрик та діагност", Phone = "+380933334455" }
    ];

    public List<Repair> Repairs { get; } =
    [
        new() { Id = 1, PlateNumber = "ВМ4821КТ", MechanicId = 1, WorkType = "Заміна масла та фільтрів", RepairDate = new DateTime(2026, 12, 01), Cost = 2450.00m, IsDone = true, Notes = "Планове ТО" },
        new() { Id = 2, PlateNumber = "АХ7712ВЕ", MechanicId = 2, WorkType = "Капітальний ремонт двигуна", RepairDate = new DateTime(2026, 12, 02), Cost = 18500.00m, IsDone = true, Notes = "Шліфування ГБЦ" },
        new() { Id = 3, PlateNumber = "КА3091МІ", MechanicId = 3, WorkType = "Комп'ютерна діагностика", RepairDate = new DateTime(2026, 12, 03), Cost = 1200.00m, IsDone = true, Notes = null },
        new() { Id = 4, PlateNumber = "ВМ9104НО", MechanicId = 1, WorkType = "Ремонт ходової частини", RepairDate = new DateTime(2026, 12, 04), Cost = 11400.00m, IsDone = true, Notes = "Заміна важелів" },
        new() { Id = 5, PlateNumber = "СМ5520АР", MechanicId = 2, WorkType = "Заміна ременя ГРМ та помпи", RepairDate = new DateTime(2026, 12, 05), Cost = 8900.00m, IsDone = true, Notes = null },
        new() { Id = 6, PlateNumber = "ВМ1468СЕ", MechanicId = 3, WorkType = "Ремонт електрообладнання", RepairDate = new DateTime(2026, 12, 06), Cost = 4600.00m, IsDone = false, Notes = "Генератор" },
        new() { Id = 7, PlateNumber = "АІ6639ТК", MechanicId = 2, WorkType = "Ремонт паливної та турбіни", RepairDate = new DateTime(2026, 12, 07), Cost = 23750.50m, IsDone = false, Notes = "Перевірка на стенді" }
    ];
}