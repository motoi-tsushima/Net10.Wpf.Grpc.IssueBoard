using System.Windows;
using Net10.Wpf.Grpc.IssueBoard.ViewModels;

namespace Net10.Wpf.Grpc.IssueBoard
{
    public partial class MainWindow : Window
    {
        private readonly IssueListViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new IssueListViewModel();
            DataContext = _viewModel;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel.LoadCommand.Execute(null);
        }
    }
}