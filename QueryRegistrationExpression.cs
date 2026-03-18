using CrossD.Core.Base.Interfaces;
using CrossD.Core.Base.ObjectModel.Common;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public class QueryRegistrationExpression<TEntity> : RegistrationExpression, IQueryRegistrationExpression
    {
        public QueryRegistrationExpression(IServiceCollection _serviceDescriptors) : base(_serviceDescriptors)
        {
            
        }

        public ISearchRegistrationExpression<TSuggestion> ConsumeSearch<TSuggestion>() where TSuggestion : ISuggestion
        {
            return new SearchRegistrationExpression<TEntity, TSuggestion>(serviceDescriptors);
        }

        public IQueryRegistrationExpression QueryUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) 
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IQueryWhere<TEntity, TArgs>), typeof(TService), serviceLifetime));
            return this;
        }

        public IReaderRegistrationExpression<TDto> ReadAs<TDto>()
        {
            return new ReaderRegistrationExpression<TEntity, TDto>(serviceDescriptors);
        }
    }
}
