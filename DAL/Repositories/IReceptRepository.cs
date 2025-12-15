using DAL.Models;

namespace DAL.Repositories;

public interface IReceptRepository
{
    Task<List<Recept>> GetAllRecepter();
    Task<List<Recept>> GetRecepterByCpr(string cpr);
    Task<Recept?> GetRecept(int id);
    Task<List<Recept>> GetRecepterForApotek(int apotekId);
    Task CreateRecept(Recept recept);
    Task<int> UpdateRecepter(List<Recept> recepter);
    Task<Recept?> GetReceptByOrdinationId(int ordinationId);
    Task UpdateOrdination(Ordination ord);
}
