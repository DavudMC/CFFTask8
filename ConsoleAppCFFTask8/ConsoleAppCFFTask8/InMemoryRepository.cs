using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCFFTask8
{
    public class InMemoryRepository<T> : IRepository<T>
    {
        private List<T> values = new List<T>();
        public T Add(T entity)
        {
            if (entity != null)
            {
                values.Add(entity);
                return entity;
            }
            return default(T);
        }

        public List<T> GetAll()
        {
            return values;
        }

        public bool Remove(T entity)
        {
            return values.Remove(entity);
        }
    }
}
