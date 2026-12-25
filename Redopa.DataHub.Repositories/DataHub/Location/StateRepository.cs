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
        public static class StateDTOSelect
        {
            public static IQueryable<StateDTO> MapStateToDTO(this IQueryable<State> data)
            {
                var method = System.Reflection.MethodBase.GetCurrentMethod();
                return data.TagWith(method.Name)
                .Select(a => new StateDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    Code = a.Code,
                    IsActive = a.IsActive,
                });
            }

        }
    }
    public interface IStateRepository
    {
        Task<StateDTO?> Get(Guid id);
        Task<List<StateDTO>> GetList();
        Task<bool> Create(string name, string code, bool isActive);
        Task<bool> Update(Guid id, string name, string code, bool isActive);
        Task<bool> Delete(Guid id);

    }
    public class StateRepository : IStateRepository
    {
        private readonly DataHubContext Context;

        public StateRepository(DataHubContext context)
        {
            Context = context;
        }

        public async Task<StateDTO?> Get(Guid id)
        {
            return await Context.States
                .Where(a => a.Id == id)
                .MapStateToDTO()
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<List<StateDTO>> GetList()
        {
            return await Context.States
                .OrderBy(a => a.Name)
                .MapStateToDTO()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> Create(string name, string code, bool isActive)
        {
            var data = new State()
            {
                Id = Guid.NewGuid(),
                Name = name,
                Code = code,
                IsActive = isActive
            };
            await Context.States.AddAsync(data);

            await Context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(Guid id, string name, string code, bool isActive)
        {
            var data = await Context.States.FindAsync(id);
            if (data != null)
            {
                data.Name = name;
                data.Code = code;
                data.IsActive = isActive;
                await Context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var data = await Context.States.FindAsync(id);

            if (data != null)
            {
                data.IsDeleted = true;
                await Context.SaveChangesAsync();
            }

            return true;
        }


    }
}

