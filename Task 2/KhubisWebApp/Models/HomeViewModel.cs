namespace KhubisWebApp.Models;

/// <summary>
/// ViewModel for the Home/Index view — carries application metadata to the Razor template.
/// </summary>
public class HomeViewModel
{
    public string Title       { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DeployedOn  { get; set; } = string.Empty;
    public string AzureUrl    { get; set; } = string.Empty;
    public string[] Features  { get; set; } = Array.Empty<string>();
}
