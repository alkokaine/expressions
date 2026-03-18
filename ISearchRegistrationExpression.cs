using CrossD.Core.Base.ObjectModel.Common;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public interface ISearchRegistrationExpression<TSuggestion> : IRegistrationExpression, IReaderRegistrationExpression where TSuggestion : ISuggestion
    {
        ISearchRegistrationExpression<TSuggestion> UsingArgs<TArgs>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
        ISearchRegistrationExpression<TSuggestion> Using<TArgs, TService>(ServiceLifetime servicesLifetime = ServiceLifetime.Scoped);
    }
}
