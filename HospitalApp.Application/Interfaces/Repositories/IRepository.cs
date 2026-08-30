using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IRepository<T> where T : TableEntity
    {
        public Task<T?> GetByIdAsync(Guid id);
        public IQueryable<T> GetAll();
        public IQueryable<T> GetAll(Expression<Func<T, bool>> expression);
        public Task<List<T>> GetAllAsync();
        public Task<List<T>> GetAllAsync(Expression<Func<T,bool>> expression);
        public Task AddAsync(T entity);
        public void Delete(T entity);
        public void Update(T entity);
        public Task<bool> SaveChangesAsync();
    }
}
