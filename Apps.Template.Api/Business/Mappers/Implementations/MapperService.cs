using Apps.Template.Api.Business.Mappers.Interfaces;
using System.Reflection;

namespace Apps.Template.Api.Business.Mappers.Implementations
{
    public class MapperService : IMapperService
    {
        public TDestination Map<TDestination>(object source) where TDestination : new()
        {
            if (source == null)
                return new TDestination();

            var destination = new TDestination();

            var sourceProperties = source.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var destinationProperties = typeof(TDestination)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => x.CanWrite);

            foreach (var destProp in destinationProperties)
            {
                var sourceProp = sourceProperties.FirstOrDefault(x =>
                    string.Equals(x.Name, destProp.Name, StringComparison.OrdinalIgnoreCase));

                if (sourceProp == null || !sourceProp.CanRead)
                    continue;

                var sourceValue = sourceProp.GetValue(source);

                if (sourceValue == null)
                    continue;

                if (destProp.PropertyType.IsAssignableFrom(sourceProp.PropertyType))
                {
                    destProp.SetValue(destination, sourceValue);
                    continue;
                }

                try
                {
                    var targetType = Nullable.GetUnderlyingType(destProp.PropertyType) ?? destProp.PropertyType;
                    var convertedValue = Convert.ChangeType(sourceValue, targetType);
                    destProp.SetValue(destination, convertedValue);
                }
                catch
                {
                    // Si no puede convertir, simplemente omite la propiedad.
                }
            }

            return destination;
        }

        public List<TDestination> Map<TDestination>(IEnumerable<object> sources) where TDestination : new()
        {
            return sources.Select(Map<TDestination>).ToList();
        }
    }
}
