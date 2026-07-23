using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.DataAccessLayer.Repositories.Abstract
{
    public interface IRepository<T> where T : BaseEntity
    {
        IQueryable<T> GetAll();

        T? GetById(int id);

        IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate);

        T Insert(T item);

        void Update(T item);

        void Delete(T item);
    }
}
