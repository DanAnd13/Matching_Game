using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Level Data")]
    [SerializeField] private GridLayoutConfig _gridConfig;
    [SerializeField] private MemoryItemSet _itemSet;

    [SerializeField] private BoardLevelManager _levelBoard;
    [SerializeField] private BoardWorldPlacement _gridPlacement;

    private List<ObjectData> _continerData;
    private ObjectData _chosenObject;
    private int _counter;
    private float _openObjectTime = 1f;
    private Coroutine _showObjects;
    private Coroutine _showCurrentObjects;

    private void Awake()
    {
        _continerData = new List<ObjectData>();
        _gridPlacement.GetPlacement(_gridConfig.DistanceFromPlayer);
    }

    public void StartGame()
    {
        _levelBoard.BuildLevel(_gridConfig, _itemSet);

        GetObjectsInfo();
    }

    public void CheckObject(ObjectData obj)
    {
        StartCoroutine(CheckObjectWithDelay(obj));
    }

    private IEnumerator CheckObjectWithDelay(ObjectData obj)
    {
        obj.Action.ShowObject(_gridConfig.TypeOfObjects, true);
        yield return new WaitForSeconds(_openObjectTime);
        if (_chosenObject == null)
        {
            _chosenObject = obj;
            _counter++;
        }
        else
        {
            _counter++;
            if (obj.ObjectID == _chosenObject.ObjectID)
            {
                if (_counter == _gridConfig.GroupSize)
                {
                    yield return new WaitForSeconds(_openObjectTime);
                    obj.Animation.PlayRightAnswer(true);
                    _chosenObject.Animation.PlayRightAnswer(true);
                    _counter = 0;
                    _chosenObject = null;
                }
            }
            else
            {
                yield return new WaitForSeconds(_openObjectTime);
                obj.Animation.PlayRightAnswer(false);
                _chosenObject.Animation.PlayRightAnswer(false);
                yield return new WaitForSeconds(_openObjectTime);
                obj.Action.ShowObject(_gridConfig.TypeOfObjects, false);
                _chosenObject.Action.ShowObject(_gridConfig.TypeOfObjects, false);
                _counter = 0;
                _chosenObject = null;
            }
        }
    }

    private void GetObjectsInfo()
    {
        foreach (var item in _levelBoard.ActiveContainers)
        {
            ObjectData data = item.GetComponentInChildren<ObjectData>();
            if (data != null)
            {
                _continerData.Add(data);
            }
        }
        if (_showObjects != null)
        {
            StopCoroutine(_showObjects);
            _showObjects = null;
        }
        _showObjects = StartCoroutine(HideObjectAfterTime());
    }

    private IEnumerator HideObjectAfterTime()
    {
        ShowAllObjects(true);
        yield return new WaitForSeconds(_gridConfig.TimeBeforeHideObjects);
        ShowAllObjects(false);
    }

    private void ShowAllObjects(bool show)
    {
        foreach (var item in _continerData)
        {
            item.Action.ShowObject(_gridConfig.TypeOfObjects, show);
        }
    }
}
