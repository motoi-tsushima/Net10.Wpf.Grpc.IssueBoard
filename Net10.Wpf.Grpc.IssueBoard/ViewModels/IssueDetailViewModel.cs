using System.Windows;
using System.Windows.Input;
using Api.Grpc.IssueBoard.Protos;
using Net10.Wpf.Grpc.IssueBoard.Commands;
using Net10.Wpf.Grpc.IssueBoard.Services;
using Net10.Wpf.Grpc.IssueBoard.Views;

namespace Net10.Wpf.Grpc.IssueBoard.ViewModels;

public class IssueDetailViewModel : ViewModelBase
{
    private readonly IssueGrpcClient _grpcClient;
    private readonly int _issueId;
    private IssueDto? _issue;

    public IssueDto? Issue
    {
        get => _issue;
        set => SetProperty(ref _issue, value);
    }

    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CloseCommand { get; }

    public Action? CloseWindow { get; set; }
    public Func<bool?>? RefreshParent { get; set; }

    public IssueDetailViewModel(int issueId)
    {
        _grpcClient = new IssueGrpcClient();
        _issueId = issueId;

        EditCommand = new RelayCommand(_ => Edit());
        DeleteCommand = new RelayCommand(_ => Delete());
        CloseCommand = new RelayCommand(_ => Close());

        LoadIssueAsync();
    }

    private async void LoadIssueAsync()
    {
        try
        {
            Issue = await _grpcClient.GetIssueAsync(_issueId);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の読み込みに失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Edit()
    {
        if (Issue == null) return;

        var editWindow = new IssueEditWindow(Issue.Id);
        editWindow.Owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (editWindow.ShowDialog() == true)
        {
            LoadIssueAsync();
            RefreshParent?.Invoke();
        }
    }

    private void Delete()
    {
        if (Issue == null) return;

        var deleteWindow = new IssueDeleteWindow(Issue.Id);
        deleteWindow.Owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (deleteWindow.ShowDialog() == true)
        {
            RefreshParent?.Invoke();
            CloseWindow?.Invoke();
        }
    }

    private void Close()
    {
        CloseWindow?.Invoke();
    }

    public string GetStatusText(IssueStatus status)
    {
        return status switch
        {
            IssueStatus.NotStarted => "未着手",
            IssueStatus.InProgress => "着手中",
            IssueStatus.ResolutionFailed => "解決失敗",
            IssueStatus.CannotVerify => "課題確認不能",
            IssueStatus.Resolved => "解決済み",
            _ => "不明"
        };
    }
}
