using System;
using System.Collections.Generic;
using System.Text;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IBaseRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetById(int? id);
        Task Add(T entity);
        Task<T> AddEntity(T entity);
        Task AddRange(IEnumerable<T> entities);
        Task Update (T entity);
        Task Delete (int id);
        Task UpdateRange (IEnumerable<T> entities);
    }
}
