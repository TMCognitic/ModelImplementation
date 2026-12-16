using CqsSample.Domain.Entities;
using Tools.Patterns.Cqs.Abstractions;

namespace CqsSample.Domain.Queries;

public record GetArtistesQuery() : IQueryDefinition<IEnumerable<Artiste>>;
