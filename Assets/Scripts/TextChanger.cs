using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _duration;

    private void Start()
    {
        Sequence sequences = DOTween.Sequence();

        sequences.Append(_text.DOText("Заменил текст", _duration));
        sequences.Append(_text.DOText(" Добавил", _duration).SetRelative());
        sequences.Append(_text.DOText("Подобрал", _duration, true, ScrambleMode.All));
    }
}
