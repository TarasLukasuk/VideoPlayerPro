namespace VideoPlayerPro.Converters;

public sealed class DurationToTimecode : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double duration;

        if (value is long longValue)
            duration = longValue;
        else if (value is double doubleValue)
            duration = doubleValue;
        else
            return DependencyProperty.UnsetValue;


        var time = TimeSpan.FromMilliseconds(Math.Max(0d, duration));

        return $"{(long)time.TotalHours:D2}:" + $"{time.Minutes:D2}:" + $"{time.Seconds:D2}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}