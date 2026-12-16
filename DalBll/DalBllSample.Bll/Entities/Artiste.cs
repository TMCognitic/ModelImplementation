using System;
using System.Collections.Generic;
using System.Text;

namespace DalBllSample.Bll.Entities
{
    public class Artiste
    {
        public int Id { get; }
        public string Nom { get; }

        public Artiste(string nom)
        {
            Nom = nom;
        }

        internal Artiste(int id, string nom) : this(nom)
        {
            Id = id;
        }
    }
}
