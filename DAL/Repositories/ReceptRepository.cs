using DAL.Models;
using DAL.Context;
using Microsoft.EntityFrameworkCore;
using DAL.Mappers;

namespace DAL.Repositories;

public class ReceptRepository : IReceptRepository
{
    private readonly AppDbContext _context;

    public ReceptRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Recept>> GetAllRecepter()
    {
        return await _context.Recepter.Include(r => r.Ordinationer).ToListAsync();
    }

    public async Task<List<Recept>> GetRecepterByCpr(string cpr)
    {
        return await _context.Recepter
            .Include(r => r.Ordinationer)
            .Where(r => r.Cpr == cpr && !r.Lukket)
            .ToListAsync();
    }

    public async Task<Recept?> GetRecept(int id)
    {
        return await _context.Recepter
            .Include(r => r.Ordinationer)
            .Include(r => r.Apotek)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Recept>> GetRecepterForApotek(int apotekId)
    {
        return await _context.Recepter
            .Include(r => r.Ordinationer)
            .Where(r => r.ApotekId == apotekId && !r.Lukket)
            .ToListAsync();
    }

    public async Task CreateRecept(Recept recept)
    {
        
        _context.Recepter.Add(recept);
        await _context.SaveChangesAsync();
    }

    public async Task<int> UpdateRecepter(List<Recept> recepter)
    {
        _context.Recepter.UpdateRange(recepter);
        return await _context.SaveChangesAsync();
    }

    public async Task<Recept?> GetReceptByOrdinationId(int ordinationId)
    {
        return await _context.Recepter
            .Include(r => r.Ordinationer)
            .FirstOrDefaultAsync(r => r.Ordinationer.Any(o => o.Id == ordinationId));
    }

    public async Task UpdateOrdination(Ordination ord)
    {
        _context.Ordinationer.Update(ord);
        await _context.SaveChangesAsync();
    }
}
