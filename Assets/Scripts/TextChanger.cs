using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text[] _text;
    [SerializeField] private float _duration;

    private void Start()
    {
        _text[0].DOText("Замена текста", _duration).SetLoops(-1, LoopType.Yoyo);
        _text[1].DOText("Дополнил текст", _duration).SetRelative().SetLoops(-1, LoopType.Yoyo);
        _text[2].DOText("Подобрал текст", _duration, true, ScrambleMode.All).SetLoops(-1, LoopType.Yoyo);
    }
}
