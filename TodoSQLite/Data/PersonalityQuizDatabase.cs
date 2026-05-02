using PersonalityQuizSQLite.Models;
using SQLite;

namespace PersonalityQuizSQLite.Data;

public class PersonalityQuizDatabase
{
    SQLiteAsyncConnection database;

    async Task Init()
    {
        if (database is not null)
            return;

        database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        var result = await database.CreateTableAsync<Question>();
    }

    public async Task<List<Question>> GetItemsAsync()
    {
        await Init();
        return await database.Table<Question>().ToListAsync();
    }

    //public async Task<List<Question>> GetItemsNotDoneAsync()
    //{
        //await Init();
        //return await database.Table<Question>().Where(t => t.Done).ToListAsync();
        
        // SQL queries are also possible
        //return await database.QueryAsync<TodoItem>("SELECT * FROM [TodoItem] WHERE [Done] = 0");
    //}

    public async Task<Question> GetItemAsync(int id)
    {
        await Init();
        return await database.Table<Question>().Where(i => i.ID == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveItemAsync(Question question)
    {
        await Init();
        if (question.ID != 0)
        {
            return await database.UpdateAsync(question);
        }
        else
        {
            return await database.InsertAsync(question);
        }
    }

    public async Task<int> DeleteItemAsync(Question question)
    {
        await Init();
        return await database.DeleteAsync(question);
    }
}