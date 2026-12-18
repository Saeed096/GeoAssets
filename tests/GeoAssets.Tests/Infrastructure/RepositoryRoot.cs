namespace GeoAssets.Tests.Infrastructure;

public static class RepositoryRoot
{
    /// <summary>The folder that holds GeoAssets.slnx, found by walking up from the test output folder.</summary>
    public static string Path { get; } = Find();

    private static string Find()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(System.IO.Path.Combine(dir.FullName, "GeoAssets.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("Repository root (GeoAssets.slnx) not found.");
    }
}
