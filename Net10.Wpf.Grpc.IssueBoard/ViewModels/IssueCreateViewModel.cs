using System.Windows;
using System.Windows.Input;
using Api.Grpc.IssueBoard.Protos;
using Net10.Wpf.Grpc.IssueBoard.Commands;
using Net10.Wpf.Grpc.IssueBoard.Services;
using Net10.Wpf.Grpc.IssueBoard.Settings;

namespace Net10.Wpf.Grpc.IssueBoard.ViewModels;

public class IssueCreateViewModel : ViewModelBase
{
    private readonly IssueGrpcClient _grpcClient;
    private string _authorName = string.Empty;
    private string _category = string.Empty;
    private string _title = string.Empty;
    private string _description = string.Empty;

    public string AuthorName
    {
        get => _authorName;
        set => SetProperty(ref _authorName, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public ICommand CreateCommand { get; }
    public ICommand CancelCommand { get; }

    public Action? CloseWindow { get; set; }
    public Func<bool>? SetDialogResult { get; set; }

    public IssueCreateViewModel()
    {
        _grpcClient = new IssueGrpcClient();

        CreateCommand = new RelayCommand(_ => CreateIssue());
        CancelCommand = new RelayCommand(_ => Cancel());

        LoadSettings();
    }

    private void LoadSettings()
    {
        var settings = UserSettings.Load();
        AuthorName = settings.AuthorName ?? string.Empty;
    }

    private async void CreateIssue()
    {
        if (!ValidateInput())
            return;

        try
        {
            var request = new CreateIssueRequest
            {
                AuthorName = AuthorName,
                Category = Category,
                Title = Title,
                Description = Description
            };

            await _grpcClient.CreateIssueAsync(request);

            SaveSettings();

            SetDialogResult?.Invoke();
            CloseWindow?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の登録に失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveSettings()
    {
        var settings = new UserSettings
        {
            AuthorName = AuthorName
        };
        settings.Save();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(AuthorName))
        {
            MessageBox.Show("記入者氏名を入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (AuthorName.Length > 50)
        {
            MessageBox.Show("記入者氏名は50文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            MessageBox.Show("課題タイトルを入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (Title.Length > 100)
        {
            MessageBox.Show("課題タイトルは100文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            MessageBox.Show("課題の文面を入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (Description.Length > 2000)
        {
            MessageBox.Show("課題の文面は2000文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(Category) && Category.Length > 30)
        {
            MessageBox.Show("カテゴリ名は30文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void Cancel()
    {
        CloseWindow?.Invoke();
    }
}
