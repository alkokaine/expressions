namespace CrossD.Core.DependencyInjection
{
    public interface IReaderRegistrationExpression
    {
        IReaderRegistrationExpression<TDto> ReadAs<TDto>();
    }
}
