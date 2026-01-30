using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GridSpawnDropAnimation : MonoBehaviour
{
    [SerializeField] private float _startOffsetY = 15f;
    [SerializeField] private float _duration = 0.5f;
    [SerializeField] private float _cascadeDelay = 0.04f;
    [SerializeField] private Ease _ease = Ease.OutCubic;

    public void AnimateContainers(List<GameObject> containers)
    {
        for (int i = 0; i < containers.Count; i++)
        {
            Transform t = containers[i].transform;
            t.DOKill();

            Vector3 finalPos = t.localPosition;
            t.localPosition = finalPos + Vector3.up * _startOffsetY;

            t.DOLocalMove(finalPos, _duration)
             .SetDelay(i * _cascadeDelay)
             .SetEase(_ease);
        }
    }
}
