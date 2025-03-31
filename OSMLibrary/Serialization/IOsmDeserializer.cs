using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    /// <summary>
    /// Defines methods for deserializing OSM XML data into <see cref="OsmData"/> objects.
    /// </summary>
    public interface IOsmDeserializer
    {
        /// <summary>
        /// Asynchronously deserializes OSM XML content from a string.
        /// </summary>
        /// <param name="input">A string containing valid OSM XML data.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
        Task<OsmData> DeserializeAsync(string input, CancellationToken cancellationToken = default);
        /// <summary>
        /// Asynchronously deserializes OSM XML data from the specified file path.
        /// </summary>
        /// <param name="path">The path to the .osm or .xml file to deserialize.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
        /// <exception cref="T:System.NotSupportedException"><paramref name="path" /> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in a non-NTFS environment.</exception>
        /// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <see cref="FileStreamOptions.Mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
        /// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.
        ///  -or-
        ///  The stream has been closed.
        ///  -or-
        ///  The disk was full (when <see cref="FileStreamOptions.PreallocationSize" /> was provided and <paramref name="path" /> was pointing to a regular file).
        ///  -or-
        ///  The file was too large (when <see cref="FileStreamOptions.PreallocationSize" /> was provided and <paramref name="path" /> was pointing to a regular file).</exception>
        /// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
        /// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
        /// <exception cref="T:System.UnauthorizedAccessException">The <see cref="FileStreamOptions.Access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <see cref="FileStreamOptions.Access" />  is <see cref="FileAccess.Write" /> or <see cref="FileAccess.ReadWrite" /> and the file or directory is set for read-only access.
        ///  -or-
        /// <see cref="F:System.IO.FileOptions.Encrypted" /> is specified for <see cref="FileStreamOptions.Options" /> , but file encryption is not supported on the current platform.</exception>
        /// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
        /// <exception cref="ArgumentException">Thrown when the file extension is not 'osm' or 'xml'.</exception>
        Task<OsmData> DeserializeFromStreamAsync(Stream stream, CancellationToken cancellationToken = default);
        /// <summary>
        /// Asynchronously deserializes OSM XML data from a stream.
        /// </summary>
        /// <param name="stream">A readable <see cref="Stream"/> containing OSM XML data.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
        Task<OsmData> DeserializeFromFileAsync(string path, CancellationToken cancellationToken = default);
    }
}
