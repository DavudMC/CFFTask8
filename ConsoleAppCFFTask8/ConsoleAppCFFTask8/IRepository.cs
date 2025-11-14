using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCFFTask8
{
    public interface IRepository<T>
    {
        public T Add(T entity);
        public bool Remove(T entity);
        public List<T> GetAll();
    }
}
