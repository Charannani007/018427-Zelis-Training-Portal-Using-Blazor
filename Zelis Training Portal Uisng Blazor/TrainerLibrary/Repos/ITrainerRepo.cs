using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public interface ITrainerRepo
    {
        Task NewTrainerAsync(Trainer trainer);
        Task UpdateTrainerAsync(int id, Trainer trainer);
        Task DeleteTrainerAsync(int id);
        Task<List<Trainer>> GetAllTrainersAsync();
        Task<Trainer> GetTrainerAsync(int id);
        Task<List<Trainer>> GetTrainersByTypeAsync(string type);
    }
}
