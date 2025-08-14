namespace Tasky.Application.Common;

/// <summary>
/// Central place to declare feature flag names used by the application.
/// Keep these in sync with the `FeatureManagement` section of appsettings.json.
/// </summary>
public static class FeatureFlags
{
    /// <summary>
    /// Enables asking for and displaying task priority in the console UI.
    /// Matches FeatureManagement:TaskPrioritization in appsettings.json.
    /// </summary>
    public const string TaskPrioritization = nameof(TaskPrioritization);
}