using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class RepositoryBase<T>(SQLContext context) where T : TableEntity
    {
        protected readonly SQLContext _context = context;
        public async Task<T?> GetByIdAsync(Guid id) => await _context.Set<T>().FindAsync(id);
        public IQueryable<T> GetAll() => _context.Set<T>();
        public IQueryable<T> GetAll(Expression<Func<T, bool>> expression) => _context.Set<T>().Where(expression);
        public async Task<List<T>> GetAllAsync() => await GetAll().ToListAsync();
        public async Task<List<T>> GetAllAsync(Expression<Func<T,bool>> expression) => await GetAll(expression).ToListAsync();
        public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);
        public void Delete(T entity) => _context.Set<T>().Remove(entity);
        public void Update(T entity) => _context.Set<T>().Update(entity);
        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                foreach (var entry in _context.ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted))
                    entry.State = EntityState.Unchanged;
                return false;
            }
        }
    }
}
