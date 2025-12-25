using System.Windows;
using Net10.Wpf.Grpc.IssueBoard.ViewModels;

namespace Net10.Wpf.Grpc.IssueBoard.Views
{
    public partial class IssueCreateWindow : Window
    {
        public IssueCreateWindow()
        {
            InitializeComponent();
            
            var viewModel = new IssueCreateViewModel();
            viewModel.CloseWindow = () => Close();
            viewModel.SetDialogResult = () => { DialogResult = true; return true; };
            DataContext = viewModel;
        }
    }
}
