using SQLite;
using MauiApp1.Models;

namespace MauiApp1.Database;

public class ExpenseDatabase
{
    private SQLiteAsyncConnection _db;

    private async Task Init()
    {
        if (_db != null) return;

        var path = Path.Combine(FileSystem.AppDataDirectory, "expense.db");
        _db = new SQLiteAsyncConnection(path);

        await _db.CreateTableAsync<Expense>();
    }

    public async Task AddExpense(Expense expense)
    {
        await Init();
        await _db.InsertAsync(expense);
    }

    public async Task<List<Expense>> GetExpenses()
    {
        await Init();
        return await _db.Table<Expense>()
                        .OrderByDescending(x => x.Date)
                        .ToListAsync();
    }

    public async Task DeleteExpense(Expense expense)
    {
        await Init();
        await _db.DeleteAsync(expense);
    }
    public async Task DeleteAllExpenses()
    {
        await Init();
        await _db.DeleteAllAsync<Expense>();
    }
    public async Task<int> GetExpenseCount()
    {
        await Init();
        return await _db.Table<Expense>().CountAsync();

    }
    public async Task<List<Expense>> GetAllExpenses()
    {
        await Init();
        return await _db.Table<Expense>().ToListAsync();
    }
    public async Task<int> UpdateExpense(Expense expense)
    {
        await Init();
        return await _db.UpdateAsync(expense);
    }
}