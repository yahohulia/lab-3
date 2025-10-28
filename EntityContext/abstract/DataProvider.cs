using System;
using System.Collections.Generic;
using System.IO;

namespace EntityContext
{
    public abstract class DataProvider<T> where T : class
    {
        public abstract IEnumerable<T> Load(string filePath);
        public abstract void Save(string filePath, IEnumerable<T> items);

        protected bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        protected void EnsureDirectoryExists(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}