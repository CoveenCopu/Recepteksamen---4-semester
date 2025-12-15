using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALRecept = DAL.Models.Recept;
using DTORecept = DTO.Models.ReceptDto;

namespace DAL.Mappers
{
    public class ReceptMapper
    {
        public static DALRecept map(DTORecept recept) {

            return new DALRecept
            {
                Id = recept.Id,
                Ydernummer = recept.Ydernummer,
                Cpr = recept.Cpr,
                Oprettet = recept.Oprettet,
                Lukket = recept.Lukket,
                ApotekId = recept.ApotekId,
                Ordinationer = recept.Ordinationer.Select(o => OrdinationMapper.map(o)).ToList()
            };
        }
        public static DTORecept map(DALRecept recept)
        {

            return new DTORecept
            {
                Id = recept.Id,
                Ydernummer = recept.Ydernummer,
                Cpr = recept.Cpr,
                Oprettet = recept.Oprettet,
                Lukket = recept.Lukket,
                ApotekId = recept.ApotekId,
                Ordinationer = recept.Ordinationer.Select(o => OrdinationMapper.map(o)).ToList()
            };
        }
    }
}
