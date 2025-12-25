using System.Windows;
using Net10.Wpf.Grpc.IssueBoard.ViewModels;

namespace Net10.Wpf.Grpc.IssueBoard.Views
{
    public partial class IssueDetailWindow : Window
    {
        public IssueDetailWindow(int issueId)
        {
            InitializeComponent();
            
            var viewModel = new IssueDetailViewModel(issueId);
            viewModel.CloseWindow = () => Close();
            viewModel.RefreshParent = () => { DialogResult = true; return true; };
            DataContext = viewModel;
        }
    }
}
