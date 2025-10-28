using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace EntityContext
{
    public class XmlDataProvider<T> : DataProvider<T> where T : class
    {
        public override IEnumerable<T> Load(string filePath)
        {
            if (!FileExists(filePath))
            {
                return Enumerable.Empty<T>();
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    if (fs.Length == 0)
                    {
                        return Enumerable.Empty<T>();
                    }
                    return (List<T>)serializer.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"ПXML deserialization error: {ex.Message}", ex);
            }
        }

        public override void Save(string filePath, IEnumerable<T> items)
        {
            EnsureDirectoryExists(filePath);
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(fs, items.ToList());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"XML serialization error: {ex.Message}", ex);
            }
        }
    }
}