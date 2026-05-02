using PersonalityQuizSQLite.Data;
using PersonalityQuizSQLite.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PersonalityQuizSQLite.Views;

public partial class TodoListPage : ContentPage, INotifyPropertyChanged
{
    PersonalityQuizDatabase database;
    public ObservableCollection<Question> Questions { get; set; } = new();

    // State properties for UI Toggling
    private bool _isQuizInProgress = true;
    public bool IsQuizInProgress
    {
        get => _isQuizInProgress;
        set { _isQuizInProgress = value; OnPropertyChanged(nameof(IsQuizInProgress)); }
    }

    private bool _isQuizFinished = false;
    public bool IsQuizFinished
    {
        get => _isQuizFinished;
        set { _isQuizFinished = value; OnPropertyChanged(nameof(IsQuizFinished)); }
    }

    private string _finalResultText;
    public string FinalResultText
    {
        get => _finalResultText;
        set { _finalResultText = value; OnPropertyChanged(nameof(FinalResultText)); }
    }

    public TodoListPage(PersonalityQuizDatabase personalityQuizDatabase)
    {
        InitializeComponent();
        database = personalityQuizDatabase;
        BindingContext = this;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await RefreshQuizState();
    }

    private async Task RefreshQuizState()
    {
        var questions = await database.GetUnansweredQuestionsAsync();
        Questions.Clear();

        foreach (var q in questions)
            Questions.Add(q);

        if (Questions.Count == 0)
        {
            await CalculateAndShowResults();
        }
        else
        {
            IsQuizInProgress = true;
            IsQuizFinished = false;
        }
    }

    private async void OnTrueClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Question q)
        {
            q.Answer = true;
            q.Answered = true;
            await database.UpdateQuestionAsync(q);
            await RefreshQuizState();
        }
    }

    private async void OnFalseClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Question q)
        {
            q.Answer = false;
            q.Answered = true;
            await database.UpdateQuestionAsync(q);
            await RefreshQuizState();
        }
    }

    private async Task CalculateAndShowResults()
    {
        var allQuestions = await database.GetAllQuestionsAsync();
        int score = allQuestions.Count(q => q.Answer == true);

        FinalResultText = score switch
        {
            5 => "Strong introvert — you love your own company and stick to logic!",
            3 or 4 => "Balanced personality — you adapt well to different situations.",
            1 or 2 => "Leaning extrovert — you enjoy people and spontaneity.",
            _ => "Full extrovert — outgoing, spontaneous, and always in the moment!"
        };

        IsQuizInProgress = false;
        IsQuizFinished = true;
    }

    private async void OnRestartClicked(object sender, EventArgs e)
    {
        await database.ResetQuizAsync();
        await RefreshQuizState();
    }
}