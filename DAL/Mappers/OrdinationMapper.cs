using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALOrdination = DAL.Models.Ordination;
using DTOOrdination = DTO.Models.OrdinationDto;

namespace DAL.Mappers
{
    public class OrdinationMapper
    {
        public static DALOrdination map(DTOOrdination ordination)
        {
            return new DALOrdination
            {
                Id = ordination.Id,
                Laegemiddel = ordination.Laegemiddel,
                Dosis = ordination.Dosis,
                AntalUdleveringer = ordination.AntalUdleveringer,
                ForetagneUdleveringer = ordination.ForetagneUdleveringer,
                ReceptId = ordination.ReceptId
            };
        }
        public static DTOOrdination map(DALOrdination ordination)
        {
            return new DTOOrdination
            {
                Id = ordination.Id,
                Laegemiddel = ordination.Laegemiddel,
                Dosis = ordination.Dosis,
                AntalUdleveringer = ordination.AntalUdleveringer,
                ForetagneUdleveringer = ordination.ForetagneUdleveringer,
                ReceptId = ordination.ReceptId
            };
        }
    }
}
