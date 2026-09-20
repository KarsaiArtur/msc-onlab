using System;
using System.Collections.Generic;
using UnityEngine;

public class Repository<T> where T : IData
{
    List<T> items = new List<T>();

    public void AddItem(T item)
    {
        items.Add(item);
    }

    public void AddItems(List<T> newItems)
    {
        items.AddRange(newItems);
    }

    public List<T> GetItems()
    {
        return items;
    }

    public void DeleteItemById(string id)
    {
        items.RemoveAll(item => item.id == id);
    }

    public void DeleteItemsByFilter(Func<T, bool> filter)
    {
        items.RemoveAll(item => filter(item));
    }

    public void ClearItems()
    {
        items.Clear();
    }

    public T GetItemById(string id)
    {
        return items.Find(item => item.id == id);
    }

    public void UpdateItem(T updatedItem)
    {
        items = items.ConvertAll(item =>
        {
            if (item.id == updatedItem.id)
            {
                return updatedItem;
            }
            return item;
        });
    }

    public List<T> GetItemsByFilter(Func<T, bool> filter)
    {
        return items.FindAll(item => filter(item));
    }

    public void UpdateByFilter(Converter<T, T> converter)
    {
        items = items.ConvertAll(converter);
    }

    public int GetIndexByFilter(Func<T, bool> filter)
    {
        return items.FindIndex(item => filter(item));
    }
}