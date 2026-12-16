using DalBllSample.Dal.Entities;
using System.Data;

namespace DalBllSample.Dal.Mappers
{
    internal static class Mappers
    {
        extension(IDataRecord record)
        {
            internal Artiste ToArtiste()
            {
                return new Artiste() { Id = (int)record["Id"], Nom = (string)record["Nom"], DateCreation = (DateTime)record["DateCreation"] };
            }
        }
    }
}
