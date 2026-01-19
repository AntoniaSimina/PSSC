namespace domain.operations;

public abstract class DomainOperation<TEntity, TResult>
    where TEntity : notnull
{
    public abstract TResult Transform(TEntity entity);
}