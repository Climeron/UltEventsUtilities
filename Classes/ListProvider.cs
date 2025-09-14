using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltEvents.CustomUtilities
{
    public static class ListProvider
    {
        public static List<object> CreateList() => new();
        public static List<object> CreateList(IEnumerable<object> collection) => new(collection);
        public static void Add(List<object> list, object item)
        {
            list.Add(item);
        }
        public static void Add(List<object> list, object item1, object item2)
        {
            list.Add(item1);
            list.Add(item2);
        }
        public static void Add(List<object> list, object item1, object item2, object item3)
        {
            list.Add(item1);
            list.Add(item2);
            list.Add(item3);
        }
        public static void Add(List<object> list, object item1, object item2, object item3, object item4)
        {
            list.Add(item1);
            list.Add(item2);
            list.Add(item3);
            list.Add(item4);
        }
        public static void Remove(List<object> list, object item)
        {
            list.Remove(item);
        }
        public static void Remove(List<object> list, object item1, object item2)
        {
            list.Remove(item1);
            list.Remove(item2);
        }
        public static void Remove(List<object> list, object item1, object item2, object item3)
        {
            list.Remove(item1);
            list.Remove(item2);
            list.Remove(item3);
        }
        public static void Remove(List<object> list, object item1, object item2, object item3, object item4)
        {
            list.Remove(item1);
            list.Remove(item2);
            list.Remove(item3);
            list.Remove(item4);
        }
        public static void RemoveAt(List<object> list, int index)
        {
            list.RemoveAt(index);
        }
        public static void RemoveRange(List<object> list, int index, int count)
        {
            list.RemoveRange(index, count);
        }
        public static object Get(List<object> list, int index, UnityEngine.Object executor)
        {
            try
            {
                return list[index];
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
        public static void Set(List<object> list, int index, object item, UnityEngine.Object executor)
        {
            try
            {
                list[index] = item;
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
        public static int Count(List<object> list) => list.Count;
        public static void Clear(List<object> list) => list.Clear();
        public static bool Contains(List<object> list, object item) => list.Contains(item);
        public static object[] ToArray(List<object> list) => list.ToArray();
        public static HashSet<object> ToHashSet(List<object> list) => new(list);
    }
}