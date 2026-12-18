using StudentRecords.Models;

namespace StudentRecords.Models;

public static class RepairStore
{
    public static List<string> WorkTypes { get; } =
    [
        "Заміна масла та фільтрів",
        "Комп'ютерна діагностика",
        "Ремонт ходової частини",
        "Заміна ременя ГРМ та помпи",
        "Капітальний ремонт двигуна",
        "Ремонт електрообладнання",
        "Ремонт паливної та турбіни"
    ];

    private static readonly List<Repair> _repairs =
    [
        new() { Id = 1, PlateNumber = "ВМ4821КТ", MechanicId = 1, WorkType = "Заміна масла та фільтрів", RepairDate = new DateTime(2026, 12, 01), Cost = 2450.00m, IsDone = true, Notes = "Планове ТО" },
        new() { Id = 2, PlateNumber = "АХ7712ВЕ", MechanicId = 2, WorkType = "Капітальний ремонт двигуна", RepairDate = new DateTime(2026, 12, 02), Cost = 18500.00m, IsDone = true, Notes = "Шліфування ГБЦ" },
        new() { Id = 3, PlateNumber = "КА3091МІ", MechanicId = 3, WorkType = "Комп'ютерна діагностика", RepairDate = new DateTime(2026, 12, 03), Cost = 1200.00m, IsDone = true, Notes = null }
    ];

    public static List<Repair> GetAll() => _repairs;
    public static Repair? Find(int id) => _repairs.FirstOrDefault(r => r.Id == id);
    public static void Add(Repair repair)
    {
        repair.Id = _repairs.Count > 0 ? _repairs.Max(r => r.Id) + 1 : 1;
        _repairs.Insert(0, repair);
    }
    public static void Remove(int id)
    {
        var item = Find(id);
        if (item is not null) _repairs.Remove(item);
    }
}