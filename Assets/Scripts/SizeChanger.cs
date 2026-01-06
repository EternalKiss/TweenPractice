using UnityEngine;
using DG.Tweening;

public class SizeChanger : MonoBehaviour
{
    [SerializeField] private Vector3 _targetSize;
    [SerializeField] private float _duration;

    private void Start()
    {
        transform.DOScale(_targetSize, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
