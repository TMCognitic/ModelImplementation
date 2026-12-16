using System;
using System.Collections.Generic;
using System.Text;

namespace CqsSample.Domain.Entities
{
    public class Artiste
    {
        public int Id { get; }
        public string Nom { get; }

        internal Artiste(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }
    }
}
