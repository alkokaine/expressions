using CrossD.Core.Base.Documents.Dto;
using CrossD.Core.Base.ServiceModel.Documents;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public class DetailsReaderRegistrationExpression<TEntity, TContainer> : RegistrationExpression, IDetailsReaderRegistrationExpression<TContainer> where TContainer: IDetailContainer
    {
        public DetailsReaderRegistrationExpression(IServiceCollection _serviceDescriptors) : base(_serviceDescriptors)
        {
        }

        public IDetailsReaderRegistrationExpression<TContainer> DetailsUsing<TArgs, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IDetailsAsync<TContainer, TArgs>), typeof(TService), lifetime));
            return this;
        }

        public IDetailsReaderRegistrationExpression<TContainer> DetailsUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IDetailsAsync<TContainer, TEntity>), typeof(TService), lifetime));
            return this;
        }
    }
}
