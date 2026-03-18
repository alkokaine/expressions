using CrossD.Core.Base.Documents.Dto;
using CrossD.Core.Base.ServiceModel.Database;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public interface IReaderRegistrationExpression<TDto> : IQueryRegistrationExpression
    {
        IReaderRegistrationExpression<TDto> EntryUsing<TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped);
        IReaderRegistrationExpression<TDto> ListUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) where TService : IReaderAsync<TDto, TArgs>, IReadArgsAsync<TDto, TArgs>;
        IReaderRegistrationExpression<TDto> PageUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped) where TService : IPageReaderAsync<TDto, TArgs>;
        IDetailsReaderRegistrationExpression<TContainer> ContainerUsing<TContainer>() where TContainer : IDetailContainer;
    }
}
