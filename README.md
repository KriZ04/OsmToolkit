# OsmToolkit

**OsmToolkit** is a lightweight and extensible .NET library for reading, writing, and filtering geographic data from [OpenStreetMap (OSM)](https://www.openstreetmap.org/). It provides a user-friendly API for working with `.osm` XML files, and supports operations on nodes, ways, and relations through the internal `OsmData` model.


## Getting Started

### 1. Install via NuGet

```bash
dotnet add package OsmToolkit
```

### 2. Register in your DI container

```csharp
var services = new ServiceCollection();
services.AddOsmToolkit();
```

### 3. Deserialize a `.osm` file

```csharp
var provider = services.BuildServiceProvider();
var deserializer = provider.GetRequiredService<IOsmXmlDeserializer>();

var data = await deserializer.DeserializeFromFileAsync("map.osm");
```

### 4. Filter entities by tag

```csharp
var finder = provider.GetRequiredService<IOsmFinder<OsmEntity>>();
var result = finder.FindByTag(data, "amenity");

foreach (var node in result.Nodes)
{
    Console.WriteLine($"{node.Id} @ {node.Latitude}, {node.Longitude}");
}
```

### 5. Serialize the modified data back to file

```csharp
var serializer = provider.GetRequiredService<IOsmXmlSerializer>();
await serializer.SerializeToFileAsync(data, "output.osm");
```

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- The following package is installed automatically:
  - `Microsoft.Extensions.Logging.Abstractions`

---

## Library Structure

- `Models` — Core data structures: `Node`, `Way`, `Relation`, `OsmEntity`, etc.
- `Serialization` — Interfaces and classes for XML serialization/deserialization
- `Finders` — Filter logic for querying entities based on tags and coordinates

---

## Example Use Cases

- Import and analyze `.osm` map data
- Extract all roads, buildings, or amenities in a region
- Preprocess map data for GIS applications
- Convert filtered OSM content to other formats (e.g., GeoJSON — planned)

---

## Logging

OsmToolkit uses structured logging via `ILogger<T>`. If a logger is injected into the serializer or deserializer, internal operations and errors will be logged automatically. If no logger is provided, a `NullLogger` is used to ensure stable operation.

Example log output:

```plaintext
[Information] Saved OSM data successfully to 'output.osm'.
[Trace] Started writing Node with ID: '12345'
[Trace] Successfully written Node with ID: '12345'
```

---

## Authors

This library was developed by Group 8 as part of the course "Rammeverk og .NET" at [HiØ](https://www.hiof.no):

- Ole Sander Skjørberg
- Mathias Hem
- Christian Øyvind Glåmseter
- Erling Kristoffer Næsset Arnesen

---

## Documentation

For detailed API documentation, usage examples and architecture diagrams, see the [full PDF documentation](./docs/OSM_prosjekt.pdf).
