using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class Repository<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Update(T oldItem, T newItem)
        {
            int index = items.IndexOf(oldItem);

            if (index >= 0)
                items[index] = newItem;
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public T? Find(Func<T, bool> predicate)
        {
            return items.FirstOrDefault(predicate);
        }

        public List<T> GetAll()
        {
            return items.ToList();
        }
    }
}