using CqsSample.Domain.Commands;
using CqsSample.Domain.Entities;
using CqsSample.Domain.Queries;
using Tools.Patterns.Cqs.Abstractions;

namespace CqsSample.Domain.Repositories;

public interface IArtisteRepository :
    IQueryHandler<GetArtistesQuery, IEnumerable<Artiste>>,
    IQueryHandler<GetArtisteByIdQuery, Artiste>,
    ICommandHandler<CreateArtisteCommand>
{
}
