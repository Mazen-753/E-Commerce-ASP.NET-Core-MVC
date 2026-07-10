using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context; 
        private readonly DbSet<T> dbSet; 
        public Repository(ApplicationDbContext context)
        {
            this._context = context;
            this.dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            dbSet.Add(entity);
            commit();
        }

        public void commit()
        {
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _context.Remove(entity);
            commit();
        }

        public IEnumerable<T> GetAll(System.Linq.Expressions.Expression<Func<T, object>>?[] includeProp = null, System.Linq.Expressions.Expression<Func<T, bool>>? expression = null, bool tracked = true)
        {
            IQueryable<T> query = dbSet; 
            if(includeProp != null)
            {
                foreach(var item in includeProp)
                {
                    query = query.Include(item);
                }
            }

            if(expression != null)
            {
                query = query.Where(expression);
            }

            if (!tracked)
            {
                query = query.AsNoTracking();
            }
            return query.ToList();
        }

        public T? GetOne(System.Linq.Expressions.Expression<Func<T, object>>?[] includeProp = null, System.Linq.Expressions.Expression<Func<T, bool>>? expression = null, bool traked = true)
        {
            return GetAll(includeProp, expression, traked).FirstOrDefault();
        }

        public void Update(T entity)
        {
            _context.Update(entity);
            commit();
        }
    }
}
