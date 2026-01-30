using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoardLevelManager : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private GridLayout3D _gridLayout;
    [SerializeField] private GridSpawnDropAnimation _spawnDropAnimation;
    [SerializeField] private List<SimpleObjectPool> _containerPool;
    [SerializeField] private MemoryItemPool _memoryItemPool;
    [Header ("Table objects")]
    [SerializeField] private Transform _table;

    private List<MemoryItemData> _itemPool;
    private SimpleObjectPool _simpleObjectPool;
    private GridLayoutConfig _gridConfig;
    private MemoryItemSet _itemSet;

    private readonly List<GameObject> _activeContainers = new();
    private readonly List<GameObject> _activeItems = new();

    public List<GameObject> ActiveContainers => _activeContainers;

    public void BuildLevel(GridLayoutConfig gridConfig, MemoryItemSet itemSet)
    {
        _gridConfig = gridConfig;
        _itemSet = itemSet;

        ClearLevel();

        GetTypeOfObjects();

        int totalSlots = _gridConfig.UniqueElementsCount * _gridConfig.GroupSize;

        for (int i = 0; i < _gridConfig.UniqueElementsCount; i++)
        {
            _memoryItemPool.WriteObjects(_gridConfig.GroupSize, itemSet.Items[i], _gridConfig.TypeOfObjects);
        }

        for (int i = 0; i < totalSlots; i++)
        {
            GameObject container = _simpleObjectPool.Get();
            if (_gridConfig.TypeOfVisualization == TypeOfVisualization.OnTable && _table!= null)
            {
                _table.gameObject.SetActive(true);
                container.transform.SetParent(_table, false);
                container.transform.localPosition = Vector3.zero;
            }
            else
            {
                container.transform.SetParent(_gridLayout.transform, false);
                container.transform.localPosition = Vector3.up * 15f;
            }
            _activeContainers.Add(container);
        }

        _gridLayout.Arrange(
            _activeContainers.Select(c => c.transform).ToList(),
            _gridConfig
        );

        _itemPool = BuildItemDataPool();
        Shuffle(_itemPool);

        for (int i = 0; i < _itemPool.Count; i++)
        {
            MemoryItemData data = _itemPool[i];
            GameObject item = _memoryItemPool.Get(data);
            if (item == null)
            {
                Debug.LogError($"Failed to get item for {data.Id}");
                continue;
            }
            item.transform.SetParent(_activeContainers[i].transform, false);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
            _activeItems.Add(item);

            ObjectData itemData = _activeContainers[i].GetComponentInChildren<ObjectData>();
            if (itemData != null)
            {
                itemData.ObjectID = data.Id;
            }

            if(_gridConfig.TypeOfObjects == TypeOfContainer.Carts2D && _gridConfig.TypeOfVisualization == TypeOfVisualization.OnTable)
            {
                _activeContainers[i].transform.rotation = Quaternion.Euler(-70f, 0, 0);
            }
        }
        _spawnDropAnimation.AnimateContainers(_activeContainers);
    }

    private void GetTypeOfObjects()
    {
        foreach (var item in _containerPool)
        {
            if(item.TypeOfObjects == _gridConfig.TypeOfObjects)
            {
                _simpleObjectPool = item;
            }
        }
    }

    private List<MemoryItemData> BuildItemDataPool()
    {
        List<MemoryItemData> list = new();

        for (int i = 0; i < _gridConfig.UniqueElementsCount; i++)
        {
            MemoryItemData data = _itemSet.Items[i];
            for (int g = 0; g < _gridConfig.GroupSize; g++)
                list.Add(data);
        }

        return list;
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            (list[i], list[r]) = (list[r], list[i]);
        }
    }

    public void ClearLevel()
    {
        if (_itemPool != null)
        {
            for (int i = 0; i < _activeItems.Count; i++)
            {
                _memoryItemPool.Release(_itemPool[i], _activeItems[i]);
            }
        }
        _activeItems.Clear();

        foreach (var container in _activeContainers)
            _simpleObjectPool.Release(container);
        _activeContainers.Clear();
    }
}
