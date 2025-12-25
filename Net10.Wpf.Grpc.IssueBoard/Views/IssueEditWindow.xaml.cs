using System.Windows;
using Net10.Wpf.Grpc.IssueBoard.ViewModels;

namespace Net10.Wpf.Grpc.IssueBoard.Views
{
    public partial class IssueEditWindow : Window
    {
        public IssueEditWindow(int issueId)
        {
            InitializeComponent();
            
            var viewModel = new IssueEditViewModel(issueId);
            viewModel.CloseWindow = () => Close();
            viewModel.SetDialogResult = () => { DialogResult = true; return true; };
            DataContext = viewModel;
        }
    }
}
