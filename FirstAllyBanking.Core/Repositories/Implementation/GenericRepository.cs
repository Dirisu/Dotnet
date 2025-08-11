using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirstAllyBanking.Core.Context;
using FirstAllyBanking.Core.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace FirstAllyBanking.Core.Repositories.Implementation
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly FirstAllyBankingDBContext _context;
        public GenericRepository(FirstAllyBankingDBContext context)
        {
            _context = context;
        }
        public async Task<TEntity> GetByIdAsync(string id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return _context.Set<TEntity>().ToList();
        }
        public IQueryable<TEntity> GetQueryableAsync()
        {
            return _context.Set<TEntity>().AsQueryable();
        }
        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            return entity;
        }
        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            return entity;
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;
            _context.Set<TEntity>().Remove(entity);
            return true;
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
