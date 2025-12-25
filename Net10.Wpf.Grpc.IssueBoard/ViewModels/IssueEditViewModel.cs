using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Api.Grpc.IssueBoard.Protos;
using Net10.Wpf.Grpc.IssueBoard.Commands;
using Net10.Wpf.Grpc.IssueBoard.Services;

namespace Net10.Wpf.Grpc.IssueBoard.ViewModels;

public class IssueEditViewModel : ViewModelBase
{
    private readonly IssueGrpcClient _grpcClient;
    private readonly int _issueId;
    private IssueDto? _originalIssue;

    private string _authorName = string.Empty;
    private string _createdAt = string.Empty;
    private string _category = string.Empty;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private IssueStatus _status;
    private string _resolution = string.Empty;
    private string _resolverName = string.Empty;

    public string AuthorName
    {
        get => _authorName;
        set => SetProperty(ref _authorName, value);
    }

    public string CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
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

    public IssueStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string Resolution
    {
        get => _resolution;
        set => SetProperty(ref _resolution, value);
    }

    public string ResolverName
    {
        get => _resolverName;
        set => SetProperty(ref _resolverName, value);
    }

    public ObservableCollection<StatusItem> StatusItems { get; } = new()
    {
        new StatusItem(IssueStatus.NotStarted, "未着手"),
        new StatusItem(IssueStatus.InProgress, "着手中"),
        new StatusItem(IssueStatus.ResolutionFailed, "解決失敗"),
        new StatusItem(IssueStatus.CannotVerify, "課題確認不能"),
        new StatusItem(IssueStatus.Resolved, "解決済み")
    };

    public ICommand UpdateCommand { get; }
    public ICommand CancelCommand { get; }

    public Action? CloseWindow { get; set; }
    public Func<bool>? SetDialogResult { get; set; }

    public IssueEditViewModel(int issueId)
    {
        _grpcClient = new IssueGrpcClient();
        _issueId = issueId;

        UpdateCommand = new RelayCommand(_ => UpdateIssue());
        CancelCommand = new RelayCommand(_ => Cancel());

        LoadIssueAsync();
    }

    private async void LoadIssueAsync()
    {
        try
        {
            _originalIssue = await _grpcClient.GetIssueAsync(_issueId);
            
            AuthorName = _originalIssue.AuthorName;
            CreatedAt = _originalIssue.CreatedAt.ToDateTime().ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss");
            Category = _originalIssue.Category ?? string.Empty;
            Title = _originalIssue.Title;
            Description = _originalIssue.Description;
            Status = _originalIssue.Status;
            Resolution = _originalIssue.Resolution ?? string.Empty;
            ResolverName = _originalIssue.ResolverName ?? string.Empty;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の読み込みに失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void UpdateIssue()
    {
        if (!ValidateInput())
            return;

        try
        {
            var request = new UpdateIssueRequest
            {
                Id = _issueId,
                Category = Category,
                Title = Title,
                Description = Description,
                Status = Status,
                Resolution = Resolution,
                ResolverName = ResolverName
            };

            await _grpcClient.UpdateIssueAsync(request);
            SetDialogResult?.Invoke();
            CloseWindow?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の更新に失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool ValidateInput()
    {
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

        if (!string.IsNullOrWhiteSpace(Resolution) && Resolution.Length > 2000)
        {
            MessageBox.Show("解決の文面は2000文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(ResolverName) && ResolverName.Length > 50)
        {
            MessageBox.Show("解決担当者名は50文字以内で入力してください。", "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void Cancel()
    {
        CloseWindow?.Invoke();
    }
}

public class StatusItem
{
    public IssueStatus Value { get; }
    public string Display { get; }

    public StatusItem(IssueStatus value, string display)
    {
        Value = value;
        Display = display;
    }
}
