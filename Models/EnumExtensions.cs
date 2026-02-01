using System.ComponentModel;
using System.Reflection;

namespace Wordle_Score_Tracker.Models;

public static class EnumExtensions
{
    public static string ToDisplayString(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attr = field?.GetCustomAttribute<DescriptionAttribute>();
        return attr?.Description ?? value.ToString();
    }
}