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
    public class RepositoryBase<T>(SQLContext _context) where T : TableEntity
    {
        protected readonly SQLContext Context = _context;

        public async Task<T?> GetByIdAsync(Guid id) => await Context.Set<T>().FindAsync(id);
        public IQueryable<T> GetAll() => Context.Set<T>();
        public IQueryable<T> GetAll(Expression<Func<T, bool>> expression) => Context.Set<T>().Where(expression);
        public async Task<List<T>> GetAllAsync() => await GetAll().ToListAsync();
        public async Task<List<T>> GetAllAsync(Expression<Func<T,bool>> expression) => await GetAll(expression).ToListAsync();
        public async Task AddAsync(T entity) => await Context.Set<T>().AddAsync(entity);
        public void Delete(T entity) => Context.Set<T>().Remove(entity);
        public void Update(T entity) => Context.Set<T>().Update(entity);
        public async Task SaveChangesAsync() => await Context.SaveChangesAsync();
    }
}
