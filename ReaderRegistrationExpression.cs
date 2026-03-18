using CrossD.Core.Base.Documents.Dto;
using CrossD.Core.Base.ServiceModel.Database;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public class ReaderRegistrationExpression<TEntity, TDto> : QueryRegistrationExpression<TEntity>, IReaderRegistrationExpression<TDto>
    {
        public ReaderRegistrationExpression(IServiceCollection _serviceDescriptors) : base(_serviceDescriptors)
        {
        }

        public IReaderRegistrationExpression<TDto> EntryUsing<TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) 
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IReadBySource<TDto, TEntity>), typeof(TService), serviceLifetime));
            return this;
        }

        public IReaderRegistrationExpression<TDto> ListUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) where TService : IReaderAsync<TDto, TArgs>, IReadArgsAsync<TDto, TArgs>
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IReaderAsync<TDto, TArgs>), typeof(TService), serviceLifetime));
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IReadArgsAsync<TDto, TArgs>), typeof(TService), serviceLifetime));
            return this;
        }

        public IReaderRegistrationExpression<TDto> PageUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) where TService : IPageReaderAsync<TDto, TArgs>
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(IPageReaderAsync<TDto, TArgs>), typeof(TService), serviceLifetime));
            return this;
        }
     
        public IDetailsReaderRegistrationExpression<TContainer> ContainerUsing<TContainer>() where TContainer : IDetailContainer
        {
            return new DetailsReaderRegistrationExpression<TEntity, TContainer>(serviceDescriptors);
        }
    }
}
