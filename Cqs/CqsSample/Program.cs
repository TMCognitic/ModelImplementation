using CqsSample.Domain.Commands;
using CqsSample.Domain.Entities;
using CqsSample.Domain.Queries;
using CqsSample.Domain.Repositories;
using CqsSample.Domain.Services;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using Tools.Patterns.Results;

const string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MusicDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

DbConnection dbConnection = new SqlConnection(connectionString);
IArtisteRepository artisteRepository = new ArtisteService(dbConnection);


//Result result = artisteRepository.Handle(new CreateArtisteCommand("Axel Rose"));

//if (result.IsFailure)
//{
//    Console.WriteLine(result.Error);
//}

//Result<IEnumerable<Artiste>> getResult = artisteRepository.Handle(new GetArtistesQuery());

//if(getResult.IsSuccess)
//{
//    foreach(Artiste artiste in getResult.Value)
//    {
//        Console.WriteLine($"{artiste.Id:D2} : {artiste.Nom}");
//    }
//}

Result<Artiste> getByIdResult = artisteRepository.Handle(new GetArtisteByIdQuery(4));

if(getByIdResult.IsSuccess)
{
    Artiste artiste = getByIdResult.Value;
    Console.WriteLine($"{artiste.Id:D2} : {artiste.Nom}");
}
else
{
    Console.WriteLine(getByIdResult.Error);
}
