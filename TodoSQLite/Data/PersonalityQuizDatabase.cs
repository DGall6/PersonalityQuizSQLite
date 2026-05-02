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
        await database.CreateTableAsync<Question>();

        var count = await database.Table<Question>().CountAsync();
        if (count == 0)
        {
            var initialQuestions = new List<Question>
            {
                new Question { Text = "Do you prefer to spend time alone over time with others?", Image = "friends.avif", ImageDescription = "Friends hanging out" },
                new Question { Text = "Are you someone who plans ahead?", Image = "planner.webp", ImageDescription = "Planner" },
                new Question { Text = "Do you prefer sticking to what you know over trying new things?", Image = "trying_new_things.jpg", ImageDescription = "Someone bungee jumping" },
                new Question { Text = "Are you more of a pessimist over being an optimist?", Image = "glass_half_full.jpg", ImageDescription = "Glass half full" },
                new Question { Text = "Do you prefer to focus on the small details over the big picture?", Image = "puzzle.jpg", ImageDescription = "An incomplete jigsaw puzzle" }
            };
            await database.InsertAllAsync(initialQuestions);
        }

        // Sets Answered and Answer fields to FALSE and NULL when the app opens
        await database.ExecuteAsync("UPDATE Question SET Answered = 0, Answer = NULL");
    }

    public async Task<List<Question>> GetAllQuestionsAsync()
    {
        await Init();
        return await database.Table<Question>().ToListAsync();
    }

    public async Task<List<Question>> GetUnansweredQuestionsAsync()
    {
        await Init();
        return await database.Table<Question>().Where(t => !t.Answered).ToListAsync();
    }

    public async Task UpdateQuestionAsync(Question question)
    {
        await Init();
        await database.UpdateAsync(question);
    }

    public async Task ResetQuizAsync()
    {
        await Init();
        await database.ExecuteAsync("UPDATE Question SET Answered = FALSE, Answer = NULL");
    }
}