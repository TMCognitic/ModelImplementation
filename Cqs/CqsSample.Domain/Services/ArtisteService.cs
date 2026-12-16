using CqsSample.Domain.Commands;
using CqsSample.Domain.Entities;
using CqsSample.Domain.Mappers;
using CqsSample.Domain.Queries;
using CqsSample.Domain.Repositories;
using System.Data.Common;
using Tools.Database;
using Tools.Patterns.Results;

namespace CqsSample.Domain.Services;

public class ArtisteService : IArtisteRepository
{
    private readonly DbConnection _connection;

    public ArtisteService(DbConnection connection)
    {
        _connection = connection;
        _connection.Open();
    }

    public Result Handle(CreateArtisteCommand command)
    {
        try
        {
            if(string.IsNullOrWhiteSpace(command.Nom))
            {
                return Error.Create("Artiste.Create", "Nom est invalide");
            }

            int rowsCount = _connection.ExecuteNonQuery("CSP_CreerArtiste", true, command);

            if (rowsCount is not 1)
                return Result.Failure(Error.Create("Artiste.Create", "Something wrong"));

            return Result.Success();
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    public Result<IEnumerable<Artiste>> Handle(GetArtistesQuery query)
    {
        try
        {
            return Result<IEnumerable<Artiste>>.Success(_connection.ExecuteReader("SELECT Id, Nom, DateCreation FROM Artiste;", (dr) => dr.ToArtiste()));
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    public Result<Artiste> Handle(GetArtisteByIdQuery query)
    {
        try
        {
            Artiste? artiste = _connection.ExecuteReader("SELECT Id, Nom, DateCreation FROM Artiste WHERE Id = @Id;", (dr) => dr.ToArtiste(), parameters: query).SingleOrDefault();

            if(artiste is null)
            {
                return Error.Create("Artiste.GetById", "Artiste non trouvé");
            }

            return Result<Artiste>.Success(artiste);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
