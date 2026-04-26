using Ardalis.Specification;
using CRUDRestApi.Core.Interfaces;

namespace CRUDRestApi.Core.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class, IEntity
    {
        Task Save();
        Task<TEntity?> GetItemBySpec(ISpecification<TEntity> specification);
        Task<IEnumerable<TEntity>> GetListBySpec(ISpecification<TEntity> specification);
        Task<TEntity?> GetById(int id);
        Task Insert(TEntity entity);
        Task Delete(object id);
        public void Delete(TEntity entity);
        public void Update(TEntity entity);
    }
}
