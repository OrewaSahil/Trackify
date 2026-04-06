using SQLite;

namespace MauiApp1.Models;

using MauiApp1.Helpers;



public class Expense
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; }

    public string Category { get; set; }

    public double Amount { get; set; }

    public DateTime Date { get; set; }


    public string Icon => CategoryIconHelper.GetIcon(Category);

    public string Type { get; set; } = "Expense";
}