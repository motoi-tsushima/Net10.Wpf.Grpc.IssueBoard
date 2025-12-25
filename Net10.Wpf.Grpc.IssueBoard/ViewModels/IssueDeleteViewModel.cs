using System.Windows;
using System.Windows.Input;
using Api.Grpc.IssueBoard.Protos;
using Net10.Wpf.Grpc.IssueBoard.Commands;
using Net10.Wpf.Grpc.IssueBoard.Services;

namespace Net10.Wpf.Grpc.IssueBoard.ViewModels;

public class IssueDeleteViewModel : ViewModelBase
{
    private readonly IssueGrpcClient _grpcClient;
    private readonly int _issueId;
    private IssueDto? _issue;

    public IssueDto? Issue
    {
        get => _issue;
        set => SetProperty(ref _issue, value);
    }

    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }

    public Action? CloseWindow { get; set; }
    public Func<bool>? SetDialogResult { get; set; }

    public IssueDeleteViewModel(int issueId)
    {
        _grpcClient = new IssueGrpcClient();
        _issueId = issueId;

        DeleteCommand = new RelayCommand(_ => DeleteIssue());
        CancelCommand = new RelayCommand(_ => Cancel());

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

    private async void DeleteIssue()
    {
        try
        {
            await _grpcClient.DeleteIssueAsync(_issueId);
            SetDialogResult?.Invoke();
            CloseWindow?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の削除に失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel()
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
