using Microsoft.EntityFrameworkCore;
using RestoranApp.DataAccessLayer.Context;
using RestoranApp.DataAccessLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.DataAccessLayer.Repositories.Concrete
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext context;
        protected readonly DbSet<T> dbSet;

        public Repository(AppDbContext context)
        {
            this.context = context;
            dbSet = context.Set<T>();
        }

        public IQueryable<T> GetAll()
        {
            return dbSet;
        }

        public T? GetById(int id)
        {
            return dbSet.Find(id);
        }

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate)
        {
            return dbSet.Where(predicate);
        }

        public T Insert(T item)
        {
            dbSet.Add(item);
            return item;
        }

        public void Update(T item)
        {
            var tracked = context.ChangeTracker
                .Entries<T>()
                .FirstOrDefault(x => x.Entity.Id == item.Id);

            if (tracked != null)
                tracked.State = EntityState.Detached;

            dbSet.Update(item);
        }

        public void Delete(T item)
        {
            var tracked = context.ChangeTracker
         .Entries<T>()
         .FirstOrDefault(x => x.Entity.Id == item.Id);

            if (tracked != null)
                tracked.State = EntityState.Detached;

            dbSet.Remove(item);
        }
    }
}
