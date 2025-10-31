using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public interface ITechnologyRepo
    {
        Task NewTechnologyAsync(Technology technology);
        Task UpdateTechnologyAsync(int id, Technology technology);
        Task DeleteTechnologyAsync(int id);
        Task<Technology> GetTechnologyAsync(int id);
        Task<List<Technology>> GetAllTechnologiesAsync();
        Task<List<Technology>> GetTechnologiesByLevelAsync(string level);
    }
}
