using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    /// <summary>
    /// стартовая точка регистрации сервисов
    /// </summary>
    public class RegistrationExpression : IRegistrationExpression {
        protected readonly IServiceCollection serviceDescriptors;
        public RegistrationExpression(IServiceCollection _serviceDescriptors) {
            serviceDescriptors = _serviceDescriptors;
        }

        public IEntityRegistrationExpression<TEntty> UseEntry<TEntty, TKey>() where TEntty: class
        {
            return new EntityRegistrationExpression<TEntty, TKey>(serviceDescriptors);
        }
    }
}
