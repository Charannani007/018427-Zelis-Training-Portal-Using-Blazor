using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public class EFTrainerRepo : ITrainerRepo
    {
        ZelisTrainerDBContext ctx = new ZelisTrainerDBContext();
        public async Task DeleteTrainerAsync(int id)
        {
            Trainer trainer = await GetTrainerAsync(id);
            try
            {
                ctx.Trainer.Remove(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }

        public Task<List<Trainer>> GetAllTrainersAsync()
        {
            return ctx.Trainer.ToListAsync();
        }

        public async Task<Trainer> GetTrainerAsync(int id)
        {
            try
            {
                Trainer tech = await (from c in ctx.Trainer where c.TrainerId == id select c).FirstAsync();
                if (tech == null)
                {
                    throw new TrainerException("No Tariner found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }

        public async Task<List<Trainer>> GetTrainersByTypeAsync(string type)
        {
            try
            {
                List<Trainer> tech = await (from c in ctx.Trainer where c.TrainerType == type select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainerException("No Tariner found based on type");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }

        public async Task NewTrainerAsync(Trainer trainer)
        {
            try
            {
                ctx.Trainer.Add(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }

        }

        public async Task UpdateTrainerAsync(int id, Trainer trainer)
        {
            Trainer tech = await GetTrainerAsync(id);
            try
            {
                tech.TrainerName = trainer.TrainerName;
                tech.TrainerType = trainer.TrainerType;
                tech.Email = trainer.Email;
                tech.Phone = trainer.Phone;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }
    }
}
