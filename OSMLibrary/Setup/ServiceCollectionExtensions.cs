using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OsmToolkit.Finders;
using OsmToolkit.Models;
using OsmToolkit.Serialization;
using OsmToolkit.Serialization.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Setup
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOsmToolkit(this IServiceCollection services)
        {
            services.TryAddTransient<IOsmXmlSerializer, OsmXmlSerializer>();
            services.TryAddTransient<IOsmXmlDeserializer, OsmXmlDeserializer>();
            services.TryAddTransient<IOsmFinder<OsmEntity>, OsmEntityFinder>();
            return services;
        }
    }
}
