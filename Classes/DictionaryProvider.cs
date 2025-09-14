using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltEvents.CustomUtilities
{
    public static class DictionaryProvider
    {
        public static Dictionary<object, object> CreateDictionary() => new();
        public static void Remove(Dictionary<object, object> dict, object key)
        {
            dict.Remove(key);
        }
        public static object Get(Dictionary<object, object> dict, object key, UnityEngine.Object executor)
        {
            try
            {
                return dict[key];
            }
            catch (KeyNotFoundException)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - There was an attempt to get a dictionary element by a non-existent key."), executor);
            }
            catch (Exception ex)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - Throwed unknown exception:\n{ex}."), executor);
            }
            return null;
        }
        public static void Set(Dictionary<object, object> dict, object key, object value) => dict[key] = value;
        public static bool TryAdd(Dictionary<object, object> dict, object key, object value)
        {
            if (dict.ContainsKey(key))
                return false;
            dict[key] = value;
            return true;
        }
        public static void Clear(Dictionary<object, object> dict) => dict.Clear();
        public static bool ContainsKey(Dictionary<object, object> dict, object key) => dict.ContainsKey(key);
        public static bool ContainsValue(Dictionary<object, object> dict, object value) => dict.ContainsValue(value);
        public static IEnumerable<object> Keys(Dictionary<object, object> dict) => dict.Keys;
        public static IEnumerable<object> Values(Dictionary<object, object> dict) => dict.Values;
        public static int Count(Dictionary<object, object> dict) => dict.Count;
    }
}