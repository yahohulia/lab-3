using System;
using System.Collections.Generic;
using System.Linq;
using Entity; 

namespace EntityContext
{
    public class EntityContext<T> where T : class
    {
        private List<T> _items;
        private readonly string _filePath;
        private readonly DataProvider<T> _provider;

        public EntityContext(string filePath, DataProvider<T> provider)
        {
            _filePath = filePath;
            _provider = provider;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _items = _provider.Load(_filePath).ToList();
            }
            catch (Exception ex)
            {
                _items = new List<T>();
                throw new Exception($"Failed to load data: {ex.Message}", ex);
            }
        }

        public void SaveChanges()
        {
            _provider.Save(_filePath, _items);
        }

        public IEnumerable<T> GetAll()
        {
            return _items;
        }

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T GetById(Guid id, Func<T, Guid> idSelector)
        {
            return _items.FirstOrDefault(item => idSelector(item) == id);
        }

        public void Remove(T item)
        {
            _items.Remove(item);
        }
    }
}