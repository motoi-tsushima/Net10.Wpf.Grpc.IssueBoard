using System.Globalization;
using System.Windows.Data;
using Api.Grpc.IssueBoard.Protos;

namespace Net10.Wpf.Grpc.IssueBoard.Converters;

public class StatusToStringConverter : IValueConverter
{
    public object Convert(object value, System.Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IssueStatus status)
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
        return string.Empty;
    }

    public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
