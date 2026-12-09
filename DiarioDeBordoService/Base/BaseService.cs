using System;
using System.Collections.Generic;
using System.Text;
using DiarioDeBordoDomain.Base;
using DiarioDeBordoRepository.Base;

namespace DiarioDeBordoService.Base
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : BaseEntity<int>
    {
        private readonly IBaseRepository<TEntity> _baseRepository;

        public BaseService(IBaseRepository<TEntity> baseRepository)
        {
            _baseRepository = baseRepository;
        }

        public void AttachObject(object obj)
        {
            _baseRepository.AttachObject(obj);
        }

        public TEntity Add(TEntity obj)
        {
            _baseRepository.Insert(obj);
            return obj;
        }

        public TEntity Update(TEntity obj)
        {
            _baseRepository.Update(obj);
            return obj;
        }

        public void Delete(int id)
        {
            _baseRepository.Delete(id);
        }

        public IList<TEntity> Get(IList<string>? includes = null)
        {
            return _baseRepository.Select(includes);
        }

        public TEntity? GetById(int id, IList<string>? includes = null)
        {
            return _baseRepository.Select(id, includes);
        }
    }
}