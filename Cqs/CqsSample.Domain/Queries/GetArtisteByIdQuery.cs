using CqsSample.Domain.Entities;
using Tools.Patterns.Cqs.Abstractions;

namespace CqsSample.Domain.Queries
{
    public record GetArtisteByIdQuery(int Id) : IQueryDefinition<Artiste>;
}
