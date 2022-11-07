namespace Starchive.Rules;

public interface IStarchiveRule
{
    /// <summary>
    /// Run the given Starchive Rule to perform a single operation on the files
    /// Send the user's Input through a constructor.
    /// </summary>
    /// <returns>The file list, which may or may not have been changed</returns>
    void Run();
}
