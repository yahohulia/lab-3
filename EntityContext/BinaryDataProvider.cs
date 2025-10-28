using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;

namespace EntityContext
{
    public class BinaryDataProvider<T> : DataProvider<T> where T : class
    {
        public override IEnumerable<T> Load(string filePath)
        {
            if (!FileExists(filePath))
            {
                return Enumerable.Empty<T>();
            }

            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    if (fs.Length == 0)
                    {
                        return Enumerable.Empty<T>();
                    }

#pragma warning disable SYSLIB0011
                    return (IEnumerable<T>)formatter.Deserialize(fs);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Binary deserialize error: {ex.Message}", ex);
            }
        }

        public override void Save(string filePath, IEnumerable<T> items)
        {
            EnsureDirectoryExists(filePath);
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate))
                {
#pragma warning disable SYSLIB0011
                    formatter.Serialize(fs, items);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Binary serialize error: {ex.Message}", ex);
            }
        }
    }
}