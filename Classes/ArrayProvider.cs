using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UltEvents.CustomUtilities
{
    public static class ArrayProvider
    {
        public static object[] CreateArray(int length) => new object[length];
        public static object[] CreateArray(IEnumerable<object> collection) => collection.ToArray();
        public static object Get(object[] array, int index, UnityEngine.Object executor)
        {
            try
            {
                return array[index];
            }
            catch (KeyNotFoundException)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - There was an attempt to get an element with a non-existent index."), executor);
            }
            catch (Exception ex)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - Throwed unknown exception:\n{ex}."), executor);
            }
            return null;
        }
        public static void Set(object[] array, int index, object item, UnityEngine.Object executor)
        {
            try
            {
                array[index] = item;
            }
            catch (KeyNotFoundException)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - There was an attempt to set an element with a non-existent index."), executor);
            }
            catch (Exception ex)
            {
                Debug.LogException(new KeyNotFoundException($"{executor} - Throwed unknown exception:\n{ex}."), executor);
            }
            return;
        }
        public static int Length(object[] array) => array.Length;
        public static void Clear(object[] array)
        {
            for (int i = 0; i < array.Length; i++)
                array[i] = default;
        }
        public static bool Contains(object[] array, object item)
        {
            foreach (object arrayItem in array)
                if (Equals(arrayItem, item))
                    return true;
            return false;
        }
        public static List<object> ToList(object[] array) => new(array);
        public static HashSet<object> ToHashSet(object[] array) => new(array);
    }
}