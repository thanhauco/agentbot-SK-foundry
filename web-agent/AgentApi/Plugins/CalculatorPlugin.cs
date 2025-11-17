using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Plugin that provides mathematical calculation functions.
/// </summary>
public class CalculatorPlugin
{
    [KernelFunction, Description("Adds two numbers together")]
    public double Add(
        [Description("The first number")] double a,
        [Description("The second number")] double b)
    {
        return a + b;
    }

    [KernelFunction, Description("Subtracts the second number from the first")]
    public double Subtract(
        [Description("The first number")] double a,
        [Description("The second number")] double b)
    {
        return a - b;
    }

    [KernelFunction, Description("Multiplies two numbers together")]
    public double Multiply(
        [Description("The first number")] double a,
        [Description("The second number")] double b)
    {
        return a * b;
    }

    [KernelFunction, Description("Divides the first number by the second")]
    public string Divide(
        [Description("The dividend (number to be divided)")] double a,
        [Description("The divisor (number to divide by)")] double b)
    {
        if (b == 0)
            return "Error: Cannot divide by zero.";
        
        var result = a / b;
        return result.ToString("G10");
    }

    [KernelFunction, Description("Calculates the power of a number")]
    public double Power(
        [Description("The base number")] double baseNum,
        [Description("The exponent")] double exponent)
    {
        return Math.Pow(baseNum, exponent);
    }

    [KernelFunction, Description("Calculates the square root of a number")]
    public string SquareRoot(
        [Description("The number to find the square root of")] double number)
    {
        if (number < 0)
            return "Error: Cannot calculate square root of a negative number.";
        
        return Math.Sqrt(number).ToString("G10");
    }

    [KernelFunction, Description("Calculates the percentage of a number")]
    public double Percentage(
        [Description("The number to calculate percentage of")] double number,
        [Description("The percentage value")] double percent)
    {
        return number * (percent / 100);
    }

    [KernelFunction, Description("Calculates the factorial of a non-negative integer")]
    public string Factorial(
        [Description("The non-negative integer to calculate factorial of")] int n)
    {
        if (n < 0)
            return "Error: Factorial is not defined for negative numbers.";
        if (n > 20)
            return "Error: Number too large (maximum is 20 to avoid overflow).";

        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        
        return result.ToString();
    }

    [KernelFunction, Description("Converts a number from one unit to another (temperature, length, weight)")]
    public string ConvertUnit(
        [Description("The value to convert")] double value,
        [Description("The source unit (e.g., 'celsius', 'fahrenheit', 'miles', 'kilometers', 'pounds', 'kilograms')")] string fromUnit,
        [Description("The target unit (e.g., 'celsius', 'fahrenheit', 'miles', 'kilometers', 'pounds', 'kilograms')")] string toUnit)
    {
        fromUnit = fromUnit.ToLowerInvariant().Trim();
        toUnit = toUnit.ToLowerInvariant().Trim();

        // Temperature conversions
        if (fromUnit == "celsius" && toUnit == "fahrenheit")
            return $"{value}°C = {(value * 9 / 5) + 32:F2}°F";
        if (fromUnit == "fahrenheit" && toUnit == "celsius")
            return $"{value}°F = {(value - 32) * 5 / 9:F2}°C";

        // Length conversions
        if (fromUnit == "miles" && toUnit == "kilometers")
            return $"{value} miles = {value * 1.60934:F2} kilometers";
        if (fromUnit == "kilometers" && toUnit == "miles")
            return $"{value} kilometers = {value / 1.60934:F2} miles";
        if (fromUnit == "feet" && toUnit == "meters")
            return $"{value} feet = {value * 0.3048:F2} meters";
        if (fromUnit == "meters" && toUnit == "feet")
            return $"{value} meters = {value / 0.3048:F2} feet";

        // Weight conversions
        if (fromUnit == "pounds" && toUnit == "kilograms")
            return $"{value} pounds = {value * 0.453592:F2} kilograms";
        if (fromUnit == "kilograms" && toUnit == "pounds")
            return $"{value} kilograms = {value / 0.453592:F2} pounds";

        return $"Sorry, I don't know how to convert from {fromUnit} to {toUnit}.";
    }
}
