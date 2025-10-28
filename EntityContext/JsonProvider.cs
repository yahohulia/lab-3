using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EntityContext
{
    public class JsonProvider<T> : DataProvider<T> where T : class
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public override IEnumerable<T> Load(string filePath)
        {
            if (!FileExists(filePath))
            {
                return Enumerable.Empty<T>();
            }

            try
            {
                string jsonString = File.ReadAllText(filePath);
                if (string.IsNullOrEmpty(jsonString))
                {
                    return Enumerable.Empty<T>();
                }
                return JsonSerializer.Deserialize<IEnumerable<T>>(jsonString) ?? Enumerable.Empty<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error JSON Deserialize: {ex.Message}", ex);
            }
        }

        public override void Save(string filePath, IEnumerable<T> items)
        {
            EnsureDirectoryExists(filePath);
            try
            {
                string jsonString = JsonSerializer.Serialize(items, _options);
                File.WriteAllText(filePath, jsonString);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error JSON Serialize: {ex.Message}", ex);
            }
        }
    }
}