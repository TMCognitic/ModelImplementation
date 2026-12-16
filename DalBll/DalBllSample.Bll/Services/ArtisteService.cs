using IDalArtisteRepository = DalBllSample.Dal.Repositories.IArtisteRepository;


using DalBllSample.Bll.Entities;
using DalBllSample.Bll.Repositories;
using DalBllSample.Bll.Mappers;
using Tools.Patterns.Results;

namespace DalBllSample.Bll.Services
{
    public class ArtisteService : IArtisteRepository
    {
        private readonly IDalArtisteRepository _artisteRepository;

        public ArtisteService(IDalArtisteRepository artisteRepository)
        {
            _artisteRepository = artisteRepository;
        }

        public Result<IEnumerable<Artiste>> Get()
        {
            return _artisteRepository.Get().Select(a => a.ToBll());
        }

        public Result<Artiste> Get(int id)
        {
            return _artisteRepository.Get(id)?.ToBll();
        }

        public Result Create(Artiste artiste)
        {
            if (string.IsNullOrWhiteSpace(artiste.Nom))
                return Result.Failure(Error.Create("Artiste.Create", "Nom invalide"));

            return _artisteRepository.Create(artiste.ToDal());
        }
    }
}
