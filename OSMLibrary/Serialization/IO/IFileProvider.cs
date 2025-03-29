namespace OsmToolkit.Serialization.IO
{
    internal interface IFileProvider
    {
        Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default);
    }
}