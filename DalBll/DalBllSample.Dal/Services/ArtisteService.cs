using DalBllSample.Dal.Entities;
using DalBllSample.Dal.Mappers;
using DalBllSample.Dal.Repositories;
using System.Data.Common;
using Tools.Database;
using Tools.Patterns.Results;

namespace DalBllSample.Dal.Services;

public class ArtisteService : IArtisteRepository
{
    private readonly DbConnection _connection;

    public ArtisteService(DbConnection connection)
    {
        _connection = connection;
        _connection.Open();
    }
    
    public Result<IEnumerable<Artiste>> Get()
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

    public Result<Artiste> Get(int id)
    {
        try
        {
            Artiste? artiste = _connection.ExecuteReader("SELECT Id, Nom, DateCreation FROM Artiste WHERE Id = @Id;", (dr) => dr.ToArtiste(), parameters: new { id }).SingleOrDefault();

            if (artiste is null)
                return Error.Create("Artiste.GetById", "Artiste non trouvé");

            return Result<Artiste>.Success(artiste);
        }
        catch (Exception ex)
        {
            return ex;
        }
        
    }

    public Result Create(Artiste artiste)
    {
        try
        {
            int rowsCount = _connection.ExecuteNonQuery("CSP_CreerArtiste", true, new { artiste.Nom });

            if (rowsCount is not 1)
                return Result.Failure(Error.Create("Artiste.Create", "Something wrong"));

            return Result.Success();
        }
        catch (Exception ex)
        {
            if(ex.Message == "Le nom de l'artiste est invalide")
                return Result.Failure(Error.Create("Artiste.Create", "Nom invalide"));

            return Result.Failure(Error.Create("Artiste.Create", ex.Message));
        }
    }

}
