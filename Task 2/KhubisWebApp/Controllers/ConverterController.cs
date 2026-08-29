using Microsoft.AspNetCore.Mvc;
using KhubisWebApp.Models;

namespace KhubisWebApp.Controllers;

/// <summary>
/// ConverterController — provides a multi-category unit conversion feature.
/// Demonstrates custom application logic beyond the default template.
/// </summary>
public class ConverterController : Controller
{
    public IActionResult Index() => View(new ConverterModel());

    [HttpPost]
    public IActionResult Convert(ConverterModel model)
    {
        if (!ModelState.IsValid) return View("Index", model);

        model.Result = model.Category switch
        {
            "temperature" => ConvertTemperature(model.Value, model.FromUnit),
            "distance"    => ConvertDistance(model.Value, model.FromUnit),
            "weight"      => ConvertWeight(model.Value, model.FromUnit),
            _             => "Invalid category."
        };

        return View("Index", model);
    }

    private static string ConvertTemperature(double value, string from) => from switch
    {
        "celsius"    => $"{value:F4} °C = {value * 9 / 5 + 32:F4} °F = {value + 273.15:F4} K",
        "fahrenheit" => $"{value:F4} °F = {(value - 32) * 5 / 9:F4} °C = {(value - 32) * 5 / 9 + 273.15:F4} K",
        "kelvin"     => $"{value:F4} K = {value - 273.15:F4} °C = {(value - 273.15) * 9 / 5 + 32:F4} °F",
        _            => "Unknown unit."
    };

    private static string ConvertDistance(double value, string from) => from switch
    {
        "km"     => $"{value:F4} km = {value * 0.621371:F4} miles = {value * 1000:F4} m",
        "miles"  => $"{value:F4} miles = {value / 0.621371:F4} km = {value * 1609.34:F4} m",
        "metres" => $"{value:F4} m = {value / 1000:F4} km = {value / 1609.34:F4} miles",
        _        => "Unknown unit."
    };

    private static string ConvertWeight(double value, string from) => from switch
    {
        "kg"     => $"{value:F4} kg = {value * 2.20462:F4} lb = {value * 1000:F4} g",
        "pounds" => $"{value:F4} lb = {value / 2.20462:F4} kg = {value / 2.20462 * 1000:F4} g",
        "grams"  => $"{value:F4} g = {value / 1000:F4} kg = {value / 453.592:F4} lb",
        _        => "Unknown unit."
    };
}
