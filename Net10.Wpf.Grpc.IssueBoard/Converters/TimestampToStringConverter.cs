using System.Globalization;
using System.Windows.Data;
using Google.Protobuf.WellKnownTypes;

namespace Net10.Wpf.Grpc.IssueBoard.Converters;

public class TimestampToStringConverter : IValueConverter
{
    public object Convert(object value, System.Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Timestamp timestamp)
        {
            var format = parameter as string ?? "yyyy/MM/dd HH:mm";
            return timestamp.ToDateTime().ToLocalTime().ToString(format);
        }
        return string.Empty;
    }

    public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
