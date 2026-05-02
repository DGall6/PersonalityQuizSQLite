using SQLite;

namespace PersonalityQuizSQLite.Models;

public class Question
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public string Text { get; set; }
    public string Image { get; set; }
    public string ImageDescription { get; set; }
    public bool Answered { get; set; } = false;
    public bool? Answer { get; set; } = null;
}
