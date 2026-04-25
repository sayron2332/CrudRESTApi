using Ardalis.Specification;
using CRUDRestApi.Core.Interfaces;

namespace CRUDRestApi.Core.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class, IEntity
    {
        Task Save();
        Task<TEntity?> GetItemBySpec(ISpecification<TEntity> specification);
        IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> specification);
        Task<TEntity?> GetById(object id);
        Task Insert(TEntity entity);
        Task Delete(object id);
        Task Delete(TEntity entityToDelete);
        Task Update(TEntity ententityToUpdate);
    }
}
