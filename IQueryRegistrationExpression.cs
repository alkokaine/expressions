using CrossD.Core.Base.ObjectModel.Common;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public interface IQueryRegistrationExpression : IRegistrationExpression, IReaderRegistrationExpression
    {
        IQueryRegistrationExpression QueryUsing<TArgs, TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped);
        ISearchRegistrationExpression<TSuggestion> ConsumeSearch<TSuggestion>() where TSuggestion : ISuggestion;
    }
}
