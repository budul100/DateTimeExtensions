using System;
using DateTimeExtensions;
using Xunit;

namespace DateTimeExtensionsTests;

public class ValueExtensionsTests
{
    #region Public Methods

    [Fact]
    public void ToBitmask_BitsOutOfRange_AreIgnored()
    {
        Assert.Equal("0101", new[] { -1, 1, 3, 9 }.ToBitmask(length: 4));
    }

    [Theory]
    [InlineData(new[] { 0 }, "1")]
    [InlineData(new[] { 0, 2 }, "101")]
    [InlineData(new[] { 3 }, "0001")]
    public void ToBitmask_Bits_ReturnsBitmask(int[] bits, string expected)
    {
        Assert.Equal(expected, bits.ToBitmask());
    }

    [Fact]
    public void ToBitmask_DatesWithBorders_ReturnsBitmaskForRange()
    {
        var dates = new DateTime[] { new(2020, 1, 10), new(2020, 1, 20) };

        // Dates outside the borders are ignored
        Assert.Equal("00100", dates.ToBitmask(new DateTime(2020, 1, 8), new DateTime(2020, 1, 12)));

        // Dates entirely outside still result in a mask of the requested length
        Assert.Equal("000", dates.ToBitmask(new DateTime(2020, 2, 1), new DateTime(2020, 2, 3)));

        // Reversed borders result in an empty mask
        Assert.Equal(string.Empty, dates.ToBitmask(new DateTime(2020, 1, 12), new DateTime(2020, 1, 8)));
        Assert.Null(dates.ToBitmask(new DateTime(2020, 1, 12), new DateTime(2020, 1, 8), defaultOnEmpty: true));
    }

    [Fact]
    public void ToBitmask_DatesWithTimeOfDay_IgnoresTime()
    {
        var dates = new DateTime[] { new(2020, 1, 10, 10, 0, 0), new(2020, 1, 12, 8, 0, 0) };

        var result = dates.ToBitmask(
            positiveBit: 'Y',
            negativeBit: 'N');

        Assert.Equal("YNY", result);
    }

    [Fact]
    public void ToBitmask_Dates_ReturnsBitmask()
    {
        var dates = new DateTime[] { DateTime.Today, DateTime.Today.AddDays(2) };
        var result = dates.ToBitmask(
            positiveBit: 'Y',
            negativeBit: 'N');

        Assert.Equal("YNY", result);
    }

    [Fact]
    public void ToBitmask_NoDates_ReturnsEmptyOrDefault()
    {
        var dates = Array.Empty<DateTime>();
        var resultWoDefault = dates.ToBitmask();
        Assert.True(string.IsNullOrEmpty(resultWoDefault));

        var resultWDefault = dates.ToBitmask(true);
        Assert.True(resultWDefault == default);
    }

    [Fact]
    public void ToBitmask_NoPositiveBits_ReturnsEmptyOrNull()
    {
        Assert.Equal(string.Empty, "0000000".GetBits().ToBitmask(length: 7));
        Assert.Null("0000000".GetBits().ToBitmask(length: 7, defaultOnEmpty: true));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("101")]
    [InlineData("0001000")]
    public void ToBitmask_RoundtripFromBits_ReturnsInput(string bitmask)
    {
        // The length overload is required, otherwise trailing negative bits are lost
        var result = bitmask.GetBits().ToBitmask(
            length: bitmask.Length);

        Assert.Equal(bitmask, result);
    }

    [Fact]
    public void ToBitmask_UnorderedDuplicateDates_ReturnsBitmask()
    {
        var dates = new DateTime[] { new(2020, 1, 12), new(2020, 1, 10), new(2020, 1, 12) };

        Assert.Equal("101", dates.ToBitmask());
    }

    [Fact]
    public void ToTimeString_SignAndDays_FormatsTime()
    {
        Assert.Equal("00:30:00", TimeSpan.FromMinutes(30).ToTimeString());
        Assert.Equal("-00:30:00", TimeSpan.FromMinutes(-30).ToTimeString());
        Assert.Null(default(TimeSpan?).ToTimeString());

        // Documents the current behaviour: days are dropped by "hh"
        Assert.Equal("06:00:00", new TimeSpan(1, 6, 0, 0).ToTimeString());

        Assert.Equal("30:00:00", new TimeSpan(1, 6, 0, 0).ToTotalTimeString());
        Assert.Equal("-25:10:00", new TimeSpan(-1, -1, -10, 0).ToTotalTimeString());
    }

    [Fact]
    public void ToTimeString_StandardFormat_HasSingleSign()
    {
        // Standard formats emit the sign themselves
        Assert.Equal("-00:30:00", TimeSpan.FromMinutes(-30).ToTimeString("c"));
        Assert.Equal("00:30:00", TimeSpan.FromMinutes(30).ToTimeString("c"));
    }

    #endregion Public Methods
}
