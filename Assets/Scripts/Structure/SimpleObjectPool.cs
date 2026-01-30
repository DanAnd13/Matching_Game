using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SimpleObjectPool : MonoBehaviour
{
    [SerializeField] private TypeOfContainer _typeOfObjects;

    public TypeOfContainer TypeOfObjects => _typeOfObjects;

    private Transform _parentWithContainers;
    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {
        _parentWithContainers = gameObject.transform;
        if (_parentWithContainers == null)
        {
            Debug.LogError("SimpleObjectPool: parentWithContainers not found");
            return;
        }

        foreach (Transform child in _parentWithContainers)
        {
            pool.Enqueue(child.gameObject);
            child.gameObject.SetActive(false);
        }
    }

    public GameObject Get()
    {
        if (pool.Count == 0)
        {
            Debug.LogWarning("SimpleObjectPool is empty");
            return null;
        }

        GameObject obj = pool.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public void Release(GameObject obj)
    {
        if (obj == null) return;

        obj.SetActive(false);
        obj.transform.SetParent(_parentWithContainers); // повертаємо під батька
        pool.Enqueue(obj);
    }

    public void Clear()
    {
        pool.Clear();
    }
}
