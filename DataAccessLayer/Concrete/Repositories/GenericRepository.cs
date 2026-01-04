using DataAccessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace DataAccessLayer.Concrete.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        Context c = new Context();
        DbSet<T> _object;

        public GenericRepository()
        {
            _object = c.Set<T>(); // dışardan gelen t parametresi hangi entity olaraktan gelirse onu al 
        }

        public void Delete(T p) // burada yazılan kodlar ıreposıtory tarafına otomatik geçiyor
        {
            var deleteEntity=c.Entry(p);
            deleteEntity.State = EntityState.Deleted; // state = durumu , entitiystate= eklenecek statenin durumu ekle 
            //_object.Remove(p);
            c.SaveChanges();
        }

        public T Get(Expression<Func<T, bool>> filter)
        {
          return _object.SingleOrDefault(filter);  //singleorderdefult kodu geriye liste değilde bir tane değer dödürmek için kullanılır

        }

        public void Insert(T p)
        {
            var addedEntitiy = c.Entry(p); // entry entitframworke bağlı bir koddur 
            addedEntitiy.State= EntityState.Added; // state = durumu , entitiystate= eklenecek statenin durumu ekle 
            //_object.Add(p);
            c.SaveChanges();
        }

        public List<T> list()
        {
            return _object.ToList();
        }

        public List<T> list(Expression<Func<T, bool>> filter)
        {
            return _object.Where(filter).ToList();
        }

        public void Update(T p)
        {
            var updatedEntitiy = c.Entry(p);
            updatedEntitiy.State = EntityState.Modified; // state = durumu , entitiystate= eklenecek statenin durumu ekle 
            c.SaveChanges();
        }
    }
}
