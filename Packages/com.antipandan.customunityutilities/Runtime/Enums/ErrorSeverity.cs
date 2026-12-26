/// <summary>
/// None represents a regular debug.log,
/// Warning represents a debug.logWarning
/// Error represents a debug.logError
/// ScenePivotal is the same as error just more urgent
/// FatalError throws an exception preventing the game from building
/// </summary>
public enum ErrorSeverity
{
    None,
    Warning,
    Error,
    ScenePivotal,
    FatalError
}