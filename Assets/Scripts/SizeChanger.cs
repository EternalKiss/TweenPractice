using UnityEngine;
using DG.Tweening;

public class SizeChanger : ObjectControl
{
    private void Start()
    {
        transform.DOScale(_vector3, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
