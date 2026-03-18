namespace CrossD.Core.DependencyInjection
{
    /// <summary>
    /// стартовая точка регистрации сервисов 
    /// </summary>
    public interface IRegistrationExpression {
        /// <summary>
        /// работаем с объектами типа <typeparamref name="TEntity"/> и ключом <typeparamref name="TKey"/>
        /// </summary>
        /// <typeparam name="TEntity">тип объектов</typeparam>
        /// <typeparam name="TKey">ключ объектов <typeparamref name="TEntity"/></typeparam>
        /// <returns>объект регистрации сервисов, работающих с объектами типа <typeparamref name="TEntity"/></returns>
        IEntityRegistrationExpression<TEntity> UseEntry<TEntity, TKey>() where TEntity : class;
    }
}
