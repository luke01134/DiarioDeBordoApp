using System;
using System.Collections.Generic;
using System.Text;
using DiarioDeBordoDomain.Base;

namespace DiarioDeBordoService.Base
{
    public interface IBaseService<TEntity> where TEntity : IBaseEntity
    {
        void AttachObject(object obj);
        TEntity Add(TEntity obj);
        TEntity Update(TEntity obj);
        void Delete(int id);
        IList<TEntity> Get(IList<string>? includes = null);
        TEntity? GetById(int id, IList<string>? includes = null);
    }
}