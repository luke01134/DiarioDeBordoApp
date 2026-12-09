using System;
using System.Collections.Generic;
using System.Text;
using DiarioDeBordoDomain.Base;
using DiarioDeBordoRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace DiarioDeBordoRepository.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity<int>
    {
        protected readonly MyDBContext _dbContext;

        public BaseRepository(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void ClearChangeTracker() => _dbContext.ChangeTracker.Clear();

        public void AttachObject(object obj) => _dbContext.Attach(obj);

        public void Insert(TEntity obj)
        {
            _dbContext.Set<TEntity>().Add(obj);
            _dbContext.SaveChanges();
        }

        public void Update(TEntity obj)
        {
            _dbContext.Entry(obj).State = EntityState.Modified;
            _dbContext.SaveChanges();
        }

        public void Delete(object id)
        {
            var entity = Select(id);
            if (entity != null)
            {
                _dbContext.Set<TEntity>().Remove(entity);
                _dbContext.SaveChanges();
            }
        }

        public IList<TEntity> Select(IList<string>? includes = null)
        {
            var dbContext = _dbContext.Set<TEntity>().AsQueryable();
            if (includes != null)
            {
                foreach (var include in includes)
                    dbContext = dbContext.Include(include);
            }
            return dbContext.ToList();
        }

        public TEntity? Select(object id, IList<string>? includes = null)
        {
            var dbContext = _dbContext.Set<TEntity>().AsQueryable();
            if (includes != null)
            {
                foreach (var include in includes)
                    dbContext = dbContext.Include(include);
            }
            return dbContext.FirstOrDefault(x => x.Id == (int)id);
        }
    }
}