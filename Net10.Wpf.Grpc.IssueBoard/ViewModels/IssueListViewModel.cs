using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Api.Grpc.IssueBoard.Protos;
using Net10.Wpf.Grpc.IssueBoard.Commands;
using Net10.Wpf.Grpc.IssueBoard.Services;
using Net10.Wpf.Grpc.IssueBoard.Views;

namespace Net10.Wpf.Grpc.IssueBoard.ViewModels;

public class IssueListViewModel : ViewModelBase
{
    private readonly IssueGrpcClient _grpcClient;
    private IssueDto? _selectedIssue;

    public ObservableCollection<IssueDto> Issues { get; } = new();

    public IssueDto? SelectedIssue
    {
        get => _selectedIssue;
        set => SetProperty(ref _selectedIssue, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand CreateCommand { get; }
    public ICommand ViewDetailCommand { get; }
    public ICommand ExitCommand { get; }

    public IssueListViewModel()
    {
        _grpcClient = new IssueGrpcClient();
        
        LoadCommand = new RelayCommand(_ => LoadIssuesAsync());
        CreateCommand = new RelayCommand(_ => CreateIssue());
        ViewDetailCommand = new RelayCommand(_ => ViewDetail(), _ => SelectedIssue != null);
        ExitCommand = new RelayCommand(_ => Exit());
    }

    private async void LoadIssuesAsync()
    {
        try
        {
            var response = await _grpcClient.GetIssuesAsync();
            Issues.Clear();
            foreach (var issue in response.Issues)
            {
                Issues.Add(issue);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"課題の読み込みに失敗しました: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CreateIssue()
    {
        var createWindow = new IssueCreateWindow();
        createWindow.Owner = Application.Current.MainWindow;
        if (createWindow.ShowDialog() == true)
        {
            LoadIssuesAsync();
        }
    }

    private void ViewDetail()
    {
        if (SelectedIssue == null) return;

        var detailWindow = new IssueDetailWindow(SelectedIssue.Id);
        detailWindow.Owner = Application.Current.MainWindow;
        if (detailWindow.ShowDialog() == true)
        {
            LoadIssuesAsync();
        }
    }

    private void Exit()
    {
        Application.Current.Shutdown();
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
