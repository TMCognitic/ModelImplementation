using DalBllSample.Dal.Entities;
using Tools.Patterns.Results;

namespace DalBllSample.Dal.Repositories;

public interface IArtisteRepository
{
    Result<IEnumerable<Artiste>> Get();
    Result<Artiste> Get(int id);
    Result Create(Artiste artiste);
}
