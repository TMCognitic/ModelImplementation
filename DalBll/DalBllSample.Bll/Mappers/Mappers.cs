using DalBllSample.Bll.Entities;
using DE = DalBllSample.Dal.Entities;

namespace DalBllSample.Bll.Mappers
{
    internal static class Mappers
    {
        internal static DE.Artiste ToDal(this Result<Artiste artiste)
        {
            return new DE.Artiste() { Id = artiste.Id, Nom =  artiste.Nom };
        }

        internal static Artiste ToBll(this DE.Artiste artiste)
        {
            return new Artiste(artiste.Id, artiste.Nom);
        }
    }
}
