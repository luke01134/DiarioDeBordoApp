using System;
using System.Collections.Generic;
using System.Text;

namespace DiarioDeBordoDomain.Base
{
    public abstract class BaseEntity<TI> : IBaseEntity
    {
        protected BaseEntity() { }
        protected BaseEntity(TI id)
        {
            Id = id;
        }

        public TI Id { get; set; }
    }
}
