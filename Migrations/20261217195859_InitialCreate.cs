using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRecords.Migrations;

/// <inheritdoc />
public partial class _20261217195859_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Mechanics",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Qualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Mechanics", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Repairs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PlateNumber = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                WorkType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RepairDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsDone = table.Column<bool>(type: "bit", nullable: false),
                MechanicId = table.Column<int>(type: "int", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Repairs", x => x.Id);
                table.ForeignKey(
                    name: "FK_Repairs_Mechanics_MechanicId",
                    column: x => x.MechanicId,
                    principalTable: "Mechanics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Mechanics",
            columns: new[] { "Id", "FullName", "Phone", "Qualification" },
            values: new object[,]
            {
                { 1, "Олександр Коваленко", "+380501112233", "Майстер з ходової та ТО (4 розряд)" },
                { 2, "Максим Бондаренко", "+380672223344", "Моторист та ГРМ (5 розряд)" },
                { 3, "Дмитро Шевченко", "+380933334455", "Автоелектрик та діагност" }
            });

        migrationBuilder.InsertData(
            table: "Repairs",
            columns: new[] { "Id", "Cost", "IsDone", "MechanicId", "Notes", "PlateNumber", "RepairDate", "WorkType" },
            values: new object[,]
            {
                { 1, 2450.00m, true, 1, "Планове ТО", "ВМ4821КТ", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Заміна масла та фільтрів" },
                { 2, 18500.00m, true, 2, "Шліфування ГБЦ", "АХ7712ВЕ", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Капітальний ремонт двигуна" },
                { 3, 1200.00m, true, 3, null, "КА3091МІ", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Комп'ютерна діагностика" },
                { 4, 11400.00m, true, 1, "Заміна важелів", "ВМ9104НО", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ремонт ходової частини" },
                { 5, 8900.00m, true, 2, null, "СМ5520АР", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Заміна ременя ГРМ та помпи" },
                { 6, 4600.00m, false, 3, "Генератор", "ВМ1468СЕ", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ремонт електрообладнання" },
                { 7, 23750.50m, false, 2, "Перевірка на стенді", "АІ6639ТК", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ремонт паливної та турбіни" },
                { 8, 2800.00m, true, 1, null, "ВК2045ВХ", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Заміна масла та фільтрів" },
                { 9, 7350.00m, false, 1, "Сайлентблоки", "АМ8310ЕН", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ремонт ходової частини" },
                { 10, 1500.00m, true, 3, "Скидання помилок", "ВС5902ОТ", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Комп'ютерна діагностика" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Repairs_MechanicId",
            table: "Repairs",
            column: "MechanicId");

        migrationBuilder.CreateIndex(
            name: "IX_Repairs_PlateNumber_RepairDate",
            table: "Repairs",
            columns: new[] { "PlateNumber", "RepairDate" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Repairs");

        migrationBuilder.DropTable(
            name: "Mechanics");
    }
}
