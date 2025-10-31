using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public class EFTechnologyRepo : ITechnologyRepo
    {
        ZelisTechnologyDBContext ctx = new ZelisTechnologyDBContext();
        public async Task DeleteTechnologyAsync(int id)
        {
            Technology tech = await GetTechnologyAsync(id);
            try
            {
                ctx.Technologies.Remove(tech);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task<List<Technology>> GetAllTechnologiesAsync()
        {
            return await ctx.Technologies.ToListAsync();
        }

        public async Task<List<Technology>> GetTechnologiesByLevelAsync(string level)
        {
            try
            {
                List<Technology> tech = await (from c in ctx.Technologies where c.TechLevel == level select c).ToListAsync();
                if (tech == null)
                {
                    throw new TechnologyException("No technology on that level");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task<Technology> GetTechnologyAsync(int id)
        {
            try
            {
                Technology tech = await (from c in ctx.Technologies where c.TechnologyId == id select c).FirstAsync();
                if (tech == null)
                {
                    throw new TechnologyException("No technology found on id");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task NewTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task UpdateTechnologyAsync(int id, Technology technology)
        {
            try
            {
                Technology tech = await GetTechnologyAsync(id);
                tech.TechName = technology.TechName;
                tech.TechLevel = technology.TechLevel;
                tech.Duration = technology.Duration;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

    }
}
