namespace Apps.Template.Api.Business.Mappers.Interfaces
{
    public interface IMapperService
    {
        TDestination Map<TDestination>(object source) 
            where TDestination : new();
        List<TDestination> Map<TDestination>(IEnumerable<object> sources) 
            where TDestination : new();
    }
}
