using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClueUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI m_ClueTitle;
    [SerializeField] private TextMeshProUGUI m_ClueSubtitle;
    [SerializeField] private TextMeshProUGUI m_ClueDescription;

    [Header("Hover")]
    [SerializeField, Min(1f)] private float m_HoverScale = 1.05f;
    [SerializeField, Min(0f)] private float m_HoverDuration = 0.14f;

    private ClueData m_ClueData;
    private Vector3 m_RestScale;
    private SimpleTween m_HoverTween;
    private int? m_HoverPointerId;

    public event Action<ClueUI, ClueData> Clicked;

    private void Awake()
    {
        m_RestScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (m_HoverScale <= 1f)
            return;

        m_HoverPointerId = eventData.pointerId;
        TweenHoverScale(m_RestScale * m_HoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId != m_HoverPointerId)
            return;

        m_HoverPointerId = null;
        TweenHoverScale(m_RestScale);
    }

    private void TweenHoverScale(Vector3 target)
    {
        m_HoverTween?.Kill();
        if (m_HoverDuration <= 0f)
        {
            m_HoverTween = null;
            transform.localScale = target;
            return;
        }

        m_HoverTween = transform.TweenScale(this, target, m_HoverDuration).SetUpdate(true);
    }

    private void OnDisable()
    {
        m_HoverTween?.Kill();
        m_HoverTween = null;
        m_HoverPointerId = null;
        transform.localScale = m_RestScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && m_ClueData != null)
            Clicked?.Invoke(this, m_ClueData);
    }

    public void FillClueData(ClueData clueData)
    {
        m_ClueData = clueData;
        m_ClueTitle.text = clueData.ClueTitle;
        m_ClueSubtitle.text = clueData.ClueSubtitle;
        m_ClueDescription.text = clueData.ClueInformation;
    }
}
