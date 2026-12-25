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
        public static class AreaDTOSelect
        {
            public static IQueryable<AreaDTO> MapAreaToDTO(this IQueryable<Area> data)
            {
                var method = System.Reflection.MethodBase.GetCurrentMethod();
                return data.TagWith(method.Name)
                .Select(a => new AreaDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    StateId = a.City.StateId,
                    StateName = a.City.State != null ? a.City.State.Name : string.Empty,
                    CityId = a.CityId,
                    CityName = a.City != null ? a.City.Name : string.Empty,
                    IsActive = a.IsActive,
                });
            }

        }
    }
    public interface IAreaRepository
    {
        Task<AreaDTO?> Get(Guid id);
        Task<List<AreaDTO>> GetListForCity(Guid cityId);
        Task<bool> Create(string name, Guid cityId, bool isActive);
        Task<bool> Update(Guid id, string name, Guid cityId, bool isActive);
        Task<bool> Delete(Guid id);

    }
    public class AreaRepository : IAreaRepository
    {
        private readonly DataHubContext Context;
        public AreaRepository(DataHubContext context)
        {
            Context = context;
        }
        public async Task<AreaDTO?> Get(Guid id)
        {
            return await Context.Areas
                .Where(a => a.Id == id)
                .MapAreaToDTO()
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }
        public async Task<List<AreaDTO>> GetListForCity(Guid cityId)
        {
            return await Context.Areas
                .Where(a => a.CityId == cityId)
                .MapAreaToDTO()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> Create(string name, Guid cityId, bool isActive)
        {
            var data = new Area()
            {
                Id = Guid.NewGuid(),
                Name = name,
                CityId = cityId,
                IsActive = isActive
            };
            await Context.Areas.AddAsync(data);

            await Context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(Guid id, string name, Guid cityId, bool isActive)
        {
            var data = await Context.Areas.FindAsync(id);
            if (data != null)
            {
                data.Name = name;
                data.CityId = cityId;
                data.IsActive = isActive;
                await Context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var data = await Context.Areas.FindAsync(id);

            if (data != null)
            {
                data.IsDeleted = true;
                await Context.SaveChangesAsync();
            }

            return true;
        }
    }
}
