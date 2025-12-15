using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Mappers;
using DAL.Repositories;
using DTO.Models;
using DAL.Models;

namespace BLL.Services
{
    public class ReceptService
    {
        private readonly IReceptRepository _receptRepository;
        public ReceptService(IReceptRepository receptRepository)
        {
            _receptRepository = receptRepository;
        }
        public async Task <List<ReceptDto>> GetAllRecepter()
        {
            var recepter = await _receptRepository.GetAllRecepter();
            return recepter.Select(recept => ReceptMapper.map(recept)).ToList();
        }

        public async Task<ReceptDto> GetRecept(int id)
        {
            var recept = await _receptRepository.GetRecept(id);
            return ReceptMapper.map(recept);
        }

        public async Task UpdateRecepter(List<Recept> recepter)
        {
            await _receptRepository.UpdateRecepter(recepter);
        }

        public async Task UpdateOrdination(Ordination ord)
        {
            await _receptRepository.UpdateOrdination(ord);
        }

        public async Task<Recept?> GetReceptByOrdinationId(int ordinationId)
        {
            return await _receptRepository.GetReceptByOrdinationId(ordinationId);
        }

        public async Task CreateRecept(Recept recept)
        {
            await _receptRepository.CreateRecept(recept);
        }

        public async Task<List<ReceptDto>> GetRecepterByCpr(string cpr)
        {
            var recepter = await _receptRepository.GetRecepterByCpr(cpr);
            return recepter.Select(recept => ReceptMapper.map(recept)).ToList();
        }

        public async Task<List<Recept>> GetRecepterForApotek(int apotekId)
        {
            return await _receptRepository.GetRecepterForApotek(apotekId);
        }
    }
}
