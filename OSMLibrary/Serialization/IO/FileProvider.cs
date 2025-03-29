
namespace OsmToolkit.Serialization.IO
{
    internal class FileProvider : IFileProvider
    {
        public Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        {
            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);

            return Task.FromResult<Stream>(stream);
        }
    }
}