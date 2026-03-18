using CrossD.Core.Base.Documents.Dto;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public interface IDetailsReaderRegistrationExpression<TContainer> : IRegistrationExpression where TContainer : IDetailContainer
    {
        IDetailsReaderRegistrationExpression<TContainer> DetailsUsing<TArgs, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped) ;
        IDetailsReaderRegistrationExpression<TContainer> DetailsUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
    }
}
