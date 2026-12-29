namespace GeoAssets.Web.Shared.Photos;

/// <summary>The files of the asset photos (D-012). Only this class knows where they are, so they can move to another store later.</summary>
public sealed class PhotoStore(IConfiguration configuration, IHostEnvironment environment)
{
    public string Folder { get; } = Path.Combine(environment.ContentRootPath, configuration["Photos:Folder"] ?? "App_Data/photos");

    /// <summary>The photo with this name, or null when the file is not there. A name that is a path is never followed.</summary>
    public FileInfo? Find(string name)
    {
        var file = new FileInfo(Path.Combine(Folder, name));
        return name == Path.GetFileName(name) && file.Exists ? file : null;
    }

    /// <summary>Writes a photo that <see cref="PhotoImage"/> made, and returns its new random name.</summary>
    public string Save(byte[] photo, string extension)
    {
        Directory.CreateDirectory(Folder);
        var name = Guid.NewGuid().ToString("N") + extension;
        try
        {
            File.WriteAllBytes(Path.Combine(Folder, name), photo);
        }
        catch
        {
            Delete(name); // a full disk leaves half a file
            throw;
        }

        return name;
    }

    public void Delete(string name) => Find(name)?.Delete();
}
