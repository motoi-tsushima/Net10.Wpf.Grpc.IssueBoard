using System.Windows;
using Net10.Wpf.Grpc.IssueBoard.ViewModels;

namespace Net10.Wpf.Grpc.IssueBoard.Views
{
    public partial class IssueDeleteWindow : Window
    {
        public IssueDeleteWindow(int issueId)
        {
            InitializeComponent();
            
            var viewModel = new IssueDeleteViewModel(issueId);
            viewModel.CloseWindow = () => Close();
            viewModel.SetDialogResult = () => { DialogResult = true; return true; };
            DataContext = viewModel;
        }
    }
}
