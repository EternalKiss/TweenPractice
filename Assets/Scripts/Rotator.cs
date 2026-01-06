using UnityEngine;
using DG.Tweening;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 _rotate;
    [SerializeField] private float _duration;

    private void Start()
    {
        transform.DORotate(_rotate, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
