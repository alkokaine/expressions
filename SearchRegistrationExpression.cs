using CrossD.Core.Base.ObjectModel.Common;
using CrossD.Core.Base.ServiceModel.Database;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public class SearchRegistrationExpression<TConsumer, TSuggestion> : QueryRegistrationExpression<TConsumer>, ISearchRegistrationExpression<TSuggestion> where TSuggestion : ISuggestion
    {
        public SearchRegistrationExpression(IServiceCollection _serviceDescriptors) : base(_serviceDescriptors)
        {
        }

        public ISearchRegistrationExpression<TSuggestion> UsingArgs<TArgs>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TConsumer, TSuggestion, TArgs>), typeof(DefaultConsumerSearcher<TConsumer, TSuggestion, TArgs>), lifetime));
            return this;
        }

        public ISearchRegistrationExpression<TSuggestion> Using<TArgs, TService>(ServiceLifetime servicesLifetime = ServiceLifetime.Scoped)
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TConsumer, TSuggestion, TArgs>), typeof(TService), servicesLifetime));
            return this;
        }
    }
}
