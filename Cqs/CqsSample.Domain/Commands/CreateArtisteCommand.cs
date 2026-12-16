using Tools.Patterns.Cqs.Abstractions;

namespace CqsSample.Domain.Commands
{
    public record CreateArtisteCommand(string Nom) : ICommandDefinition;
}
