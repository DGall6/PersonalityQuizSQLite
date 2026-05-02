using PersonalityQuizSQLite.Data;
using PersonalityQuizSQLite.Models;
using System.Collections.ObjectModel;

namespace PersonalityQuizSQLite.Views;

public partial class TodoListPage : ContentPage
{
    PersonalityQuizDatabase database;
    
    public ObservableCollection<Question> Questions { get; set; } = new();

    public TodoListPage(PersonalityQuizDatabase personalityQuizDatabase)
	{
		InitializeComponent();
        database = personalityQuizDatabase;
        BindingContext = this;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var questions = await database.GetItemsAsync();
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Questions.Clear();
            foreach (var question in questions)
                Questions.Add(question);

        });
    }
    async void OnItemAdded(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(TodoItemPage), true, new Dictionary<string, object>
        {
            ["Question"] = new Question()
        });
    }

    private async void  CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Question question)
            return;

        await Shell.Current.GoToAsync(nameof(TodoItemPage), true, new Dictionary<string, object>
        {
            ["Question"] = question
        });
    }
}

