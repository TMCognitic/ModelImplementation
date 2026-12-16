using DalBllSample.Bll.Entities;
using Tools.Patterns.Results;

namespace DalBllSample.Bll.Repositories
{
    public interface IArtisteRepository
    {
        Result<IEnumerable<Artiste>> Get();
        Result<Artiste> Get(int id);
        Result Create(Artiste artiste);        
    }
}
