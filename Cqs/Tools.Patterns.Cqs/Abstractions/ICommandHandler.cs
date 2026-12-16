using Tools.Patterns.Results;

namespace Tools.Patterns.Cqs.Abstractions;

public interface ICommandHandler<TCommand>
    where TCommand : ICommandDefinition
{
    Result Handle(TCommand command);
}

public interface ICommandHandler<TCommand, TResult>
    where TCommand : ICommandDefinition<TResult>
{
    Result<TResult> Handle(TCommand command);
}
