using DrivingAcademy.ViewModels;
using Xunit;

public class LapTimeFormatterTests
{
    [Theory]
    [InlineData(0u, "0:00.000")]
    [InlineData(7u, "0:00.007")]
    [InlineData(59_999u, "0:59.999")]
    [InlineData(60_000u, "1:00.000")]
    [InlineData(91_300u, "1:31.300")]
    public void Format_ReturnsExpectedTime(uint input, string expected)
    {
        // Форматируем время круга для текущего набора данных.
        string actual = LapTimeFormatter.Format(input);
        // Сравниваем результат с ожидаемой строкой.
        Assert.Equal(expected, actual);
    }
}
