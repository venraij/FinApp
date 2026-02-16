using FinApp.Models;
using SQLite;

namespace FinApp.Services;

public class UserService
{
    SQLiteAsyncConnection database;
    
    async Task Init()
    {
        if (database is not null)
            return;

        database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        var result = await database.CreateTableAsync<User>();
    }
    
    public async Task<List<User>> GetUsersAsync()
    {
        await Init();
        return await database.Table<User>().ToListAsync();
    }
    
    public async Task<int> SaveItemAsync(User user)
    {
        await Init();
        if (user.Id != Guid.Empty)
            return await database.UpdateAsync(user);
        else
            return await database.InsertAsync(user);
    }

    public async Task<int> DeleteItemAsync(User item)
    {
        await Init();
        return await database.DeleteAsync(item);
    }
}