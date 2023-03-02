using AutoMapper;

namespace Finanzauto.Plaza.Application.Mappings
{
    public static class MappingExpression
    {
        public static IMappingExpression<TSource, TDestination> MapOnlyIfChanged<TSource, TDestination>(this IMappingExpression<TSource, TDestination> map)
        {
            try
            {
                map.ForAllMembers(source =>
                {
                    source.Condition((sourceObject, destObject, sourceProperty, destProperty) =>
                    {
                        if (sourceProperty == null || sourceProperty.ToString().Equals("0"))
                            sourceProperty = destProperty;
                        return sourceProperty == null? true : !sourceProperty.Equals(destProperty);
                    });
                });
                return map;
            }
            catch
            {
                return map;
            }
            
        }
    }
}