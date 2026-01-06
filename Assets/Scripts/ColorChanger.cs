using UnityEngine;
using DG.Tweening;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private MeshRenderer _sprite; 
    [SerializeField] private Color _color;
    [SerializeField] private float _duration;

    private void Start()
    {
        _sprite.material.DOColor(_color, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}
