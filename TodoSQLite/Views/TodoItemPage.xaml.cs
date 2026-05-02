using PersonalityQuizSQLite.Data;
using PersonalityQuizSQLite.Models;

namespace PersonalityQuizSQLite.Views;

[QueryProperty("Question", "Question")]
public partial class TodoItemPage : ContentPage
{
    PersonalityQuizDatabase database;

    public Question Question
	{
		get => BindingContext as Question;
		set => BindingContext = value;
	}

    public TodoItemPage(PersonalityQuizDatabase personalityQuizDatabase)
    {
        InitializeComponent();
        database = personalityQuizDatabase;
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Question.Text))
        {
            await DisplayAlertAsync("Question Required", "Please enter a question.", "OK");
            return;
        }

        await database.SaveItemAsync(Question);
        await Shell.Current.GoToAsync("..");
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (Question.ID == 0)
            return;
        await database.DeleteItemAsync(Question);
        await Shell.Current.GoToAsync("..");
    }

    async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}