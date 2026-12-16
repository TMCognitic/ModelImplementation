using DalBllSample.Bll.Entities;
using DalBllSample.Bll.Repositories;
using DalBllSample.Bll.Services;
using DE = DalBllSample.Dal.Entities;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using DR = DalBllSample.Dal.Repositories;
using DS = DalBllSample.Dal.Services;
using Tools.Patterns.Results;

Console.WriteLine("Test en cours");

const string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MusicDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

DbConnection dbConnection = new SqlConnection(connectionString);
DR.IArtisteRepository dalRepository = new DS.ArtisteService(dbConnection);
IArtisteRepository artisteRepository = new ArtisteService(dalRepository);


Artiste artiste = new Artiste("");
Result result = artisteRepository.Create(artiste);

if(result.IsFailure)
    Console.WriteLine($"{result.Error}");
        
        
        //foreach(Artiste artiste in artisteRepository.Get())
        //{
        //    Console.WriteLine($"{artiste.Id:D2} : {artiste.Nom}");
        //}
        
        Artiste? a = artisteRepository.Get(1);
        
if(a is not null)
    Console.WriteLine($"{a.Id:D2} : {a.Nom}");


