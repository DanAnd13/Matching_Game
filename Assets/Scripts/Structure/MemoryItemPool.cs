using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryItemPool : MonoBehaviour
{
    private Transform _defaultParent;
    private Dictionary<MemoryItemData, Queue<GameObject>> _pool = new();

    private void Awake()
    {
        _defaultParent = transform;
    }

    public void WriteObjects(int elementCount, MemoryItemData data, TypeOfContainer objectType)
    {
        if (!_pool.ContainsKey(data))
            _pool[data] = new Queue<GameObject>();

        for (int i = 0; i < elementCount; i++)
        {
            GameObject obj;
            if (objectType == TypeOfContainer.Carts2D)
            {
                obj = Instantiate(data.ObjectPicture, _defaultParent);
            }
            else
            {
                obj = Instantiate(data.ObjectPrefab, _defaultParent);
            }
            obj.name = $"Item_{data.Id}";
            obj.SetActive(false);

            _pool[data].Enqueue(obj);
        }
    }

    public GameObject Get(MemoryItemData data)
    {
        if (data == null || !_pool.ContainsKey(data))
            return null;

        if (_pool[data].Count == 0)
        {
            Debug.LogWarning($"MemoryItemPool is empty");
            return null;
        }

        GameObject obj = _pool[data].Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public void Release(MemoryItemData data, GameObject obj)
    {
        if (obj == null || data == null) return;

        obj.SetActive(false);
        obj.transform.parent = _defaultParent;

        if (!_pool.ContainsKey(data))
            _pool[data] = new Queue<GameObject>();

        _pool[data].Enqueue(obj);
    }

    public void Clear()
    {
        foreach (var queue in _pool.Values)
        {
            foreach (var obj in queue)
            {
                if (obj != null)
                    Destroy(obj);
            }
        }
        _pool.Clear();
    }
}
