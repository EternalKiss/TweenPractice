using UnityEngine;
using DG.Tweening;


public class Mover : ObjectControl
{
    private void Start()
    {
        transform.DOMove(_vector3, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
