using OsmToolkit;
using OsmToolkit.Serialization.Json;
using OsmToolkit.Serialization.Xml;
using System.Text;

namespace OsmToolkitTests._2._0._0.OsmJsonDeserializerTests
{
    [TestClass]
    public class OsmJsonDeserializerTests
    {
        private string _tempFilePath = string.Empty;
        private string _jsonString = string.Empty;

        [TestInitialize]
        public void Setup()
        {
            _tempFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");

            var osmContent = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                }
              ]
            }
            """;

            _jsonString = osmContent;

            File.WriteAllText(_tempFilePath, osmContent, Encoding.UTF8);

        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
            }
        }

        // DeserializeAsync
        [TestMethod]
        public async Task DeserializeAsync_WhenValidOsmJsonProvided_ShouldCreateOsmDataCorrectly()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                },
                {
                  "id": 2,
                  "visible": true,
                  "version": 1,
                  "changeset": 101,
                  "timestamp": "2023-01-01T12:01:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 12,
                  "lon": 22,
                  "tags": {
                    "name": "Node B",
                    "highway": "bus_stop"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "members": [
                    {
                      "type": "way",
                      "ref": 2,
                      "role": "outer"
                    }
                  ],
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act
            var result = await deserializer.DeserializeAsync(json);

            // Assert
            var node1 = result.Nodes[0];
            var node2 = result.Nodes[1];
            var relation = result.Relations.First();
            var members = relation.Members;

            Assert.IsNotNull(result);

            Assert.AreEqual(0.6, result.Header.Version);
            Assert.AreEqual(10, result.Bounds.MinimumLatitude);
            Assert.AreEqual(1, node1.Id);
            Assert.AreEqual("name", node1.Tags.First().Key);
            Assert.AreEqual("Node A", node1.Tags.First().Value);
            Assert.AreEqual(2, node2.Id);
            Assert.AreEqual(3, result.Ways[0].Id);
            Assert.AreEqual(4, result.Relations[0].Id);
            Assert.AreEqual(ReferenceType.way, members.First().Type);
            Assert.AreEqual(2, members.First().ReferenceId);
            Assert.AreEqual("outer", members.First().Role);
        }

        [TestMethod]
        public async Task DeserializeAsync_WithOnlyHeaderAndBounds_ShouldCreateOsmDataCorrectly()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              }
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act
            var result = await deserializer.DeserializeAsync(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Nodes.Count);
            Assert.AreEqual(0, result.Ways.Count);
            Assert.AreEqual(0, result.Relations.Count);
        }

        [TestMethod]
        public async Task DeserializeAsync_WithNoMembers_ShouldThrowArgumentNullException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                },
                {
                  "id": 2,
                  "visible": true,
                  "version": 1,
                  "changeset": 101,
                  "timestamp": "2023-01-01T12:01:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 12,
                  "lon": 22,
                  "tags": {
                    "name": "Node B",
                    "highway": "bus_stop"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act & Assert
            await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () => await deserializer.DeserializeAsync(json));
        }

        [TestMethod]
        public async Task DeserializeAsync_WhenMemberHaveNoElements_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                },
                {
                  "id": 2,
                  "visible": true,
                  "version": 1,
                  "changeset": 101,
                  "timestamp": "2023-01-01T12:01:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 12,
                  "lon": 22,
                  "tags": {
                    "name": "Node B",
                    "highway": "bus_stop"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                "members": [
                    
                  ],
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act & Assert
            await Assert.ThrowsExceptionAsync<ArgumentOutOfRangeException>(async () => await deserializer.DeserializeAsync(json));
        }

        [TestMethod]
        public async Task DeserializeAsync_WhenUserIsNullInNode_ShouldThrowArgumentNullException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "members": [
                    {
                      "type": "way",
                      "ref": 2,
                      "role": "outer"
                    }
                  ],
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act && Assert
            await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () => await deserializer.DeserializeAsync(json));
        }

        [TestMethod]
        public async Task DeserializeAsync_WhenUserIsNullInWay_ShouldThrowArgumentNullException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "members": [
                    {
                      "type": "way",
                      "ref": 2,
                      "role": "outer"
                    }
                  ],
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act && Assert
            await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () => await deserializer.DeserializeAsync(json));
        }

        [TestMethod]
        public async Task DeserializeAsync_WhenUserIsNullInRelation_ShouldThrowArgumentNullException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                }
              ],
              "ways": [
                {
                  "id": 3,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:05:00Z",
                  "user": {
                    "id": 42,
                    "name": "osm_user"
                  },
                  "nodeRefs": [1, 2],
                  "tags": {
                    "highway": "footway"
                  }
                }
              ],
              "relations": [
                {
                  "id": 4,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:10:00Z",
                  "members": [
                    {
                      "type": "way",
                      "ref": 2,
                      "role": "outer"
                    }
                  ],
                  "tags": {
                    "type": "multipolygon"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act && Assert
            await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () => await deserializer.DeserializeAsync(json));
        }

        [TestMethod]
        public async Task DeserializeAsync_WhenUserHaveInvalidId_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            const string json = """
            {
              "header": {
                "version": 0.6,
                "generator": "TestGen",
                "copyright": "OSM",
                "attribution": "OSM",
                "license": "ODbL"
              },
              "bounds": {
                "minlat": 10,
                "minlon": 20,
                "maxlat": 20,
                "maxlon": 30
              },
              "nodes": [
                {
                  "id": 1,
                  "visible": true,
                  "version": 1,
                  "changeset": 100,
                  "timestamp": "2023-01-01T12:00:00Z",
                  "user": {
                    "id": 0,
                    "name": "osm_user"
                  },
                  "lat": 11,
                  "lon": 21,
                  "tags": {
                    "name": "Node A",
                    "amenity": "bench"
                  }
                }
              ]
            }
            """;

            OsmJsonDeserializer deserializer = new();

            // Act && Assert
            await Assert.ThrowsExceptionAsync<ArgumentOutOfRangeException>(async () => await deserializer.DeserializeAsync(json));
        }


        // DeserializeFromFileAsync
        [TestMethod]
        public async Task DeserializeFromFileAsync_WhenFileExist_ShouldCreateCorrectly()
        {
            // Arrange
            var file = _tempFilePath;

            OsmJsonDeserializer deserializer = new OsmJsonDeserializer();

            // Act
            var result = await deserializer.DeserializeFromFileAsync(file);

            // Assert
            Assert.IsNotNull(result);

            Assert.AreEqual(0.6, result.Header.Version);
            Assert.AreEqual("TestGen", result.Header.Generator);
            Assert.AreEqual("OSM", result.Header.Copyright);
            Assert.AreEqual("OSM", result.Header.AttributionUrl);
            Assert.AreEqual("ODbL", result.Header.LicenseUrl);
        }

        [TestMethod]
        public async Task DeserializeFromFileAsync_WhenFileDoesNotExist_ShouldThrowFileNotFoundException()
        {
            // Arrange
            var nonExistingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");

            OsmJsonDeserializer deserializer = new OsmJsonDeserializer();

            // Act & Assert
            await Assert.ThrowsExceptionAsync<FileNotFoundException>(async () => await deserializer.DeserializeFromFileAsync(nonExistingPath));            
        }

        [TestMethod]
        public async Task DeserializFromFileAsync_WhenFileFormatIsInvalid_ShouldThrowArgumentException()
        {
            // Arrange
            var nonExistingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            OsmJsonDeserializer deserializer = new OsmJsonDeserializer();

            // Act && Assert
            await Assert.ThrowsExceptionAsync<ArgumentException>(async () => await deserializer.DeserializeFromFileAsync(nonExistingPath));
        }

        // DeserializeFromStreamAsync
        [TestMethod]
        public async Task DeserializeFromStreamAsync_WithValidJsonStream_ShouldReturnOsmData()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes(_jsonString);
            using var stream = new MemoryStream(bytes);

            var deserializer = new OsmJsonDeserializer();

            // Act
            var result = await deserializer.DeserializeFromStreamAsync(stream);

            // Assert
            Assert.IsNotNull(result);

            Assert.AreEqual(0.6, result.Header.Version);
            Assert.AreEqual("TestGen", result.Header.Generator);
            Assert.AreEqual("OSM", result.Header.Copyright);
            Assert.AreEqual("OSM", result.Header.AttributionUrl);
            Assert.AreEqual("ODbL", result.Header.LicenseUrl);
        }

    }
}


