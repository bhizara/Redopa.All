using Microsoft.EntityFrameworkCore;
using Redopa.DataHub.Database.Models;
using Redopa.DataHub.Repositories.DTO;
using Redopa.DataHub.Repositories.QueryObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Repositories
{
    namespace QueryObjects
    {
        public static class CityDTOSelect
        {
            public static IQueryable<CityDTO> MapCityToDTO(this IQueryable<City> data)
            {
                var method = System.Reflection.MethodBase.GetCurrentMethod();
                return data.TagWith(method.Name)
                .Select(a => new CityDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    StateId = a.StateId,    
                    StateName = a.State != null ? a.State.Name : string.Empty,
                    IsActive = a.IsActive,
                });
            }

        }
    }

    public interface ICityRepository
    {
        Task<CityDTO?> Get(Guid id);
        Task<List<CityDTO>> GetListForState(Guid stateId);
        Task<bool> Create(string name, Guid stateId, bool isActive);
        Task<bool> Update(Guid id, string name, Guid stateId, bool isActive);
        Task<bool> Delete(Guid id);

    }

    public class CityRepository : ICityRepository
    {
        private readonly DataHubContext Context;

        public CityRepository(DataHubContext context)
        {
            Context = context;
        }

        public async Task<CityDTO?> Get(Guid id)
        {
            return await Context.Cities
                .Where(a => a.Id == id)
                .MapCityToDTO()
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<List<CityDTO>> GetListForState(Guid stateId)
        {
            return await Context.Cities
                .Where(a => a.StateId == stateId)
                .OrderBy(a => a.Name)
                .MapCityToDTO()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> Create(string name, Guid stateId, bool isActive)
        {
            var data = new City()
            {
                Id = Guid.NewGuid(),
                Name = name,
                StateId = stateId,
                IsActive = isActive
            };
            await Context.Cities.AddAsync(data);

            await Context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(Guid id, string name, Guid stateId, bool isActive)
        {
            var data = await Context.Cities.FindAsync(id);
            if (data != null)
            {
                data.Name = name;
                data.StateId = stateId;
                data.IsActive = isActive;
                await Context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var data = await Context.Cities.FindAsync(id);

            if (data != null)
            {
                data.IsDeleted = true;
                await Context.SaveChangesAsync();
            }

            return true;
        }

    }
}
