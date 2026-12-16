using CqsSample.Domain.Entities;
using System.Data;

namespace CqsSample.Domain.Mappers
{
    internal static class Mappers
    {
        extension(IDataRecord record)
        {
            public Artiste ToArtiste()
            {
                return new Artiste((int)record["Id"], (string)record["Nom"]);
            }
        }
    }
}
