using SQLite;
using TodoApp.Models;

namespace TodoApp.Data;

public class TodoDatabase
{
    private SQLiteAsyncConnection _database;

    private async Task Init()
    {
        if (_database is not null)
            return;

        // Creates the database file in the local app data folder
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "TodoSQLite.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<TodoItem>();
    }

    public async Task<List<TodoItem>> GetItemsAsync()
    {
        await Init();
        return await _database.Table<TodoItem>().ToListAsync();
    }

    public async Task<int> SaveItemAsync(TodoItem item)
    {
        await Init();
        if (item.Id != 0)
            return await _database.UpdateAsync(item);
        else
            return await _database.InsertAsync(item);
    }

    public async Task<int> DeleteItemAsync(TodoItem item)
    {
        await Init();
        return await _database.DeleteAsync(item);
    }
}