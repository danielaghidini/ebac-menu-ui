using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

// Aumenta o botao quando o mouse entra e volta ao normal quando sai
public class ButtonScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float finalScale = 1.2f;
    public float scaleDuration = .1f;

    private Vector3 _defaultScale;
    private Tween _currentTween;

    private void Awake()
    {
        _defaultScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Termina a animacao anterior antes de comecar outra
        transform.DOComplete();
        _currentTween = transform.DOScale(_defaultScale * finalScale, scaleDuration);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _currentTween.Kill();
        transform.localScale = _defaultScale;
    }

    // Quando a tela fecha, o botao volta ao tamanho normal
    private void OnDisable()
    {
        _currentTween.Kill();
        transform.localScale = _defaultScale;
    }
}
