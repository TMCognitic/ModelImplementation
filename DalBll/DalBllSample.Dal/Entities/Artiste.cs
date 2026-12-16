namespace DalBllSample.Dal.Entities;

public class Artiste
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public DateTime DateCreation { get; set; }
}
