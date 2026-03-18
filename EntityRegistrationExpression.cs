using CrossD.Core.Base.ServiceModel.Database;
using Microsoft.Extensions.DependencyInjection;
using MoreLinq;

namespace CrossD.Core.DependencyInjection
{

    public class EntityRegistrationExpression<TEntity, TKey> : RegistrationExpression, IEntityRegistrationExpression<TEntity>
        where TEntity: class
    {
        public EntityRegistrationExpression(IServiceCollection _serviceDescriptors) : base(_serviceDescriptors)
        { }
        public IEntityRegistrationExpression<TEntity> CreateUsing<T, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped) 
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IDbCreator<TEntity, T>), typeof(TService), lifetime));
            return this;
        }
        public IEntityRegistrationExpression<TEntity> DeleteUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped) 
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IDbDeleter<TEntity>), typeof(TService), lifetime));
            return this;
        }
        public IQueryRegistrationExpression QueryUsing<TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) 
        {
            var service_type = typeof(TService);

            service_type
                .GetInterfaces()
                .ForEach(interface_type => serviceDescriptors.Add(ServiceDescriptor.Describe(interface_type, service_type, serviceLifetime)));

            return new QueryRegistrationExpression<TEntity>(serviceDescriptors);
        }
        public IEntityRegistrationExpression<TEntity> RetrieveUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IAsyncKeyReader<TEntity, TKey>), typeof(TService), lifetime));
            return this;
        }
        public IEntityRegistrationExpression<TEntity> UpdateUsing<T, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped) 
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IDbUpdater<TEntity, T>), typeof(TService), lifetime));
            return this;
        }
    }
}
