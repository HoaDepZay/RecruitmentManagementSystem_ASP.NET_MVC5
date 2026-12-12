using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace RMS.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // Get single entity by ID
        T GetById(object id);

        // Get all entities
        IEnumerable<T> GetAll();

        // Find entities based on a condition
        IEnumerable<T> Find(Expression<Func<T, bool>> expression);

        // Add a new entity
        void Add(T entity);

        // Add multiple entities
        void AddRange(IEnumerable<T> entities);

        // Update an entity
        void Update(T entity);

        // Remove an entity
        void Remove(T entity);

        // Remove multiple entities
        void RemoveRange(IEnumerable<T> entities);
    }
}
