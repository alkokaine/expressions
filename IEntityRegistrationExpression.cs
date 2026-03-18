using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    /// <summary>
    /// регистрация CRUD и запросов к объектам <typeparamref name="TEntity"/>
    /// </summary>
    /// <typeparam name="TEntity">тип объектов, для которых регистрируются CRUD и запросы</typeparam>
    public interface IEntityRegistrationExpression<TEntity> : IRegistrationExpression
    {
        /// <summary>
        /// регистрация <typeparamref name="TService"/>, выполняющих создание объектов <typeparamref name="TEntity"/> через объект <typeparamref name="T"/>
        /// </summary>
        /// <typeparam name="T">объект дто</typeparam>
        /// <typeparam name="TService">сервис, выполняющий создание объектов <typeparamref name="TEntity"/></typeparam>
        /// <param name="lifetime">срок жизни сервиса</param>
        /// <returns>объект регистрации</returns>
        IEntityRegistrationExpression<TEntity> CreateUsing<T, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
        /// <summary>
        /// регистрация <typeparamref name="TService"/>, выполняющих получение объектов <typeparamref name="TEntity"/> по ключу
        /// </summary>
        /// <typeparam name="TService">сервис, выполняющий получение объектов по ключу</typeparam>
        /// <param name="lifetime">срок жизни</param>
        /// <returns>объект регистрации</returns>
        IEntityRegistrationExpression<TEntity> RetrieveUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
        /// <summary>
        /// регистрация <typeparamref name="TService"/>, выполняющих обновление объектов <typeparamref name="TEntity"/> через объект <typeparamref name="T"/>
        /// </summary>
        /// <typeparam name="T">объект дто</typeparam>
        /// <typeparam name="TService">сервис, выполняющий обновление объектов <typeparamref name="TEntity"/></typeparam>
        /// <param name="lifetime">срок жизни сервиса</param>
        /// <returns>объект регистрации</returns>
        IEntityRegistrationExpression<TEntity> UpdateUsing<T, TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
        /// <summary>
        /// регистрация <typeparamref name="TService"/>, выполняющих удаление объектов <typeparamref name="TEntity"/> 
        /// </summary>
        /// <typeparam name="TService">сервис, выполняющий удаление объектов <typeparamref name="TEntity"/></typeparam>
        /// <param name="lifetime">срок жизни сервиса</param>
        /// <returns>объект регистрации</returns>
        IEntityRegistrationExpression<TEntity> DeleteUsing<TService>(ServiceLifetime lifetime = ServiceLifetime.Scoped);
        /// <summary>
        /// регистрация сервиса запросов <typeparamref name="TService"/> к объектам <typeparamref name="TEntity"/>
        /// </summary>
        /// <typeparam name="TService"></typeparam>
        /// <param name="serviceLifetime"></param>
        /// <returns></returns>
        IQueryRegistrationExpression QueryUsing<TService>(ServiceLifetime serviceLifetime = ServiceLifetime.Scoped);
    }
}
