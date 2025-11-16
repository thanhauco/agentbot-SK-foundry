using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Plugin that provides date and time functions.
/// </summary>
public class TimePlugin
{
    [KernelFunction, Description("Gets the current local time")]
    public string GetCurrentTime()
    {
        return DateTime.Now.ToString("h:mm:ss tt");
    }

    [KernelFunction, Description("Gets the current date")]
    public string GetCurrentDate()
    {
        return DateTime.Now.ToString("MMMM dd, yyyy");
    }

    [KernelFunction, Description("Gets the current day of the week")]
    public string GetDayOfWeek()
    {
        return DateTime.Now.DayOfWeek.ToString();
    }

    [KernelFunction, Description("Gets the current date and time with timezone information")]
    public string GetCurrentDateTime()
    {
        var now = DateTimeOffset.Now;
        return $"{now:MMMM dd, yyyy 'at' h:mm:ss tt} ({now:zzz} UTC)";
    }

    [KernelFunction, Description("Gets how many days until a specific date")]
    public string GetDaysUntil(
        [Description("The target date in format MM/dd/yyyy")] string targetDate)
    {
        if (DateTime.TryParse(targetDate, out var target))
        {
            var days = (target.Date - DateTime.Today).Days;
            if (days < 0)
                return $"That date was {Math.Abs(days)} days ago.";
            if (days == 0)
                return "That date is today!";
            return $"There are {days} days until {target:MMMM dd, yyyy}.";
        }
        return "I couldn't parse that date. Please use format MM/dd/yyyy.";
    }
}
