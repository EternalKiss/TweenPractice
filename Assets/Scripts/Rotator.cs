using UnityEngine;
using DG.Tweening;

public class Rotator : ObjectControl
{
    private void Start()
    {
        transform.DORotate(_vector3, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
