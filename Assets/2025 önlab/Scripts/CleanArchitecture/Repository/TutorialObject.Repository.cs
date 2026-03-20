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
        items.RemoveAll(item => item.Id == id);
    }

    public T GetItemById(string id)
    {
        return items.Find(item => item.Id == id);
    }

    public void UpdateItem(T updatedItem)
    {
        items = items.ConvertAll(item =>
        {
            if (item.Id == updatedItem.Id)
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
}