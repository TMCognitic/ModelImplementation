using Tools.Patterns.Results;

namespace Tools.Patterns.Cqs.Abstractions;

public interface IQueryHandler<TQuery, TResult>
    where TQuery : IQueryDefinition<TResult>
{
    Result<TResult> Handle(TQuery query);
}
