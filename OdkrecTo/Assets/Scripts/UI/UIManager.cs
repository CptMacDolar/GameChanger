using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private MapUI m_MapUI;
    public MapUI MapUI => m_MapUI;

    [SerializeField] private InvestigationUI m_InvestigationUI;
    public InvestigationUI InvestigationUI => m_InvestigationUI;

    [Header("Investigation Popup")]
    [SerializeField] private InvestigationManager m_InvestigationManager;
    [SerializeField] private RectTransform m_InvestigationPopup;
    [SerializeField] private MainMenu m_PauseMenu;
    [SerializeField] private UnityEngine.UI.Button m_PopupButton;
    [SerializeField] private TMP_Text m_PopupText;
    [SerializeField, TextArea] private string m_CluePopupText = "Znalazłeś nową wskazówkę";
    [SerializeField, TextArea] private string m_PicturePopupText = "Znalazłeś nowe zdjęcie";
    [SerializeField, TextArea] private string m_MixedPopupText = "Znalazłeś nowe wskazówki i zdjęcia";
    [SerializeField, Min(0f)] private float m_PopupShowDuration = 0.32f;
    [SerializeField, Min(0f)] private float m_PopupHideDuration = 0.20f;

    [Header("Investigation Panel")]
    [SerializeField, Min(0f)] private float m_PanelOpenDuration = 0.42f;
    [SerializeField, Min(0f)] private float m_PanelCloseDuration = 0.30f;

    private const float PopupHiddenScale = 0.75f;
    private const float PanelHiddenScale = 0.65f;
    private const float PanelBottomPadding = 24f;

    [System.Flags]
    private enum PopupContents
    {
        None = 0,
        Clue = 1,
        Picture = 2,
        Mixed = Clue | Picture
    }

    private PopupContents m_PopupContents;
    private CanvasGroup m_PopupGroup;
    private Vector3 m_PopupRestScale;
    private SimpleTween m_PopupTween;
    private RectTransform m_Panel;
    private CanvasGroup m_PanelGroup;
    private Vector2 m_PanelRestPosition;
    private Vector3 m_PanelRestScale;
    private SimpleTween m_PanelTween;
    private bool m_PanelClosing;

    private void Awake()
    {
        if (m_InvestigationPopup != null && m_PopupButton != null && m_PopupText != null)
        {
            if (!m_InvestigationPopup.TryGetComponent(out m_PopupGroup))
                m_PopupGroup = m_InvestigationPopup.gameObject.AddComponent<CanvasGroup>();

            m_PopupRestScale = m_PopupButton.transform.localScale;
            m_InvestigationPopup.gameObject.SetActive(false);
        }

        if (m_InvestigationUI != null)
        {
            m_Panel = (RectTransform)m_InvestigationUI.transform;
            if (!m_Panel.TryGetComponent(out m_PanelGroup))
                m_PanelGroup = m_Panel.gameObject.AddComponent<CanvasGroup>();

            m_PanelRestPosition = m_Panel.anchoredPosition;
            m_PanelRestScale = m_Panel.localScale;
        }
    }

    private void OnEnable()
    {
        if (m_PopupGroup == null || m_InvestigationManager == null)
            return;

        m_PopupButton.onClick.AddListener(OnPopupClicked);
        m_InvestigationManager.OnClueAdded.AddListener(OnClueAdded);
        m_InvestigationManager.OnPictureAdded.AddListener(OnPictureAdded);
    }

    private void OnDisable()
    {
        if (m_PopupGroup != null)
        {
            if (m_InvestigationManager != null)
            {
                m_InvestigationManager.OnClueAdded.RemoveListener(OnClueAdded);
                m_InvestigationManager.OnPictureAdded.RemoveListener(OnPictureAdded);
            }

            m_PopupButton.onClick.RemoveListener(OnPopupClicked);
            m_PopupTween?.Kill();
            m_PopupTween = null;
            m_PopupContents = PopupContents.None;
            m_InvestigationPopup.gameObject.SetActive(false);
        }

        if (m_PanelTween != null)
        {
            m_PanelTween.Kill();
            FinishPanelTransition(!m_PanelClosing);
        }
    }

    private void OnClueAdded() => NotifyCollected(PopupContents.Clue);
    private void OnPictureAdded() => NotifyCollected(PopupContents.Picture);

    private void NotifyCollected(PopupContents collected)
    {
        bool popupVisible = m_InvestigationPopup.gameObject.activeSelf;
        if (popupVisible && !m_PopupButton.interactable)
            return;

        PopupContents contents = m_PopupContents | collected;
        if (contents == m_PopupContents)
            return;

        m_PopupContents = contents;
        m_PopupText.text = contents switch
        {
            PopupContents.Clue => m_CluePopupText,
            PopupContents.Picture => m_PicturePopupText,
            _ => m_MixedPopupText
        };

        if (!popupVisible)
            ShowPopup();
    }

    private void ShowPopup()
    {
        m_PopupGroup.alpha = 0f;
        m_PopupGroup.blocksRaycasts = true;
        m_PopupButton.interactable = true;
        Transform card = m_PopupButton.transform;
        card.localScale = m_PopupRestScale * PopupHiddenScale;
        m_InvestigationPopup.gameObject.SetActive(true);

        m_PopupTween = SimpleTween.Value(this, m_PopupGroup, 0f, 1f, m_PopupShowDuration, progress =>
            {
                const float overshoot = 1.7f;
                float offset = progress - 1f;
                float pop = 1f + offset * offset * ((overshoot + 1f) * offset + overshoot);
                card.localScale = m_PopupRestScale * Mathf.LerpUnclamped(PopupHiddenScale, 1f, pop);
                m_PopupGroup.alpha = progress;
            })
            .SetEase(TweenEase.Linear)
            .SetUpdate(true);
    }

    private void OnPopupClicked()
    {
        m_PopupButton.interactable = false;
        m_PopupTween?.Kill();

        Transform card = m_PopupButton.transform;
        Vector3 startScale = card.localScale;
        Vector3 endScale = m_PopupRestScale * PopupHiddenScale;
        float startAlpha = m_PopupGroup.alpha;
        m_PopupTween = SimpleTween.Value(this, m_PopupGroup, 0f, 1f, m_PopupHideDuration, progress =>
            {
                card.localScale = Vector3.LerpUnclamped(startScale, endScale, progress);
                m_PopupGroup.alpha = Mathf.LerpUnclamped(startAlpha, 0f, progress);
            })
            .SetEase(TweenEase.InQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                m_PopupTween = null;
                m_PopupContents = PopupContents.None;
                m_InvestigationPopup.gameObject.SetActive(false);
                SetInvestigationPanelVisible(true);
            });
    }

    public void ToggleInvestigationPanel()
    {
        if (m_Panel != null)
            SetInvestigationPanelVisible(!m_Panel.gameObject.activeSelf || m_PanelClosing);
    }

    private void SetInvestigationPanelVisible(bool visible)
    {
        if (m_Panel == null || !isActiveAndEnabled || visible == (m_Panel.gameObject.activeSelf && !m_PanelClosing))
            return;

        m_PanelTween?.Kill();
        m_PanelClosing = !visible;
        Canvas.ForceUpdateCanvases();
        Vector2 hiddenPosition = GetHiddenPanelPosition();
        Vector3 hiddenScale = m_PanelRestScale * PanelHiddenScale;
        if (!m_Panel.gameObject.activeSelf)
        {
            m_Panel.anchoredPosition = hiddenPosition;
            m_Panel.localScale = hiddenScale;
            m_Panel.gameObject.SetActive(true);
        }

        m_PanelGroup.interactable = false;
        m_PanelGroup.blocksRaycasts = false;
        Vector2 startPosition = m_Panel.anchoredPosition;
        Vector3 startScale = m_Panel.localScale;
        Vector2 endPosition = visible ? m_PanelRestPosition : hiddenPosition;
        Vector3 endScale = visible ? m_PanelRestScale : hiddenScale;
        float duration = visible ? m_PanelOpenDuration : m_PanelCloseDuration;

        m_PanelTween = SimpleTween.Value(this, m_Panel, 0f, 1f, duration, progress =>
            {
                m_Panel.anchoredPosition = Vector2.LerpUnclamped(startPosition, endPosition, progress);
                m_Panel.localScale = Vector3.LerpUnclamped(startScale, endScale, progress);
            })
            .SetEase(visible ? TweenEase.OutQuad : TweenEase.InQuad)
            .SetUpdate(true)
            .OnComplete(() => FinishPanelTransition(visible));
    }

    private Vector2 GetHiddenPanelPosition()
    {
        var parent = (RectTransform)m_Panel.parent;
        Vector2 anchorOrigin = (Vector2)m_Panel.localPosition - m_Panel.anchoredPosition;
        float topAtHiddenScale = m_Panel.rect.yMax * m_PanelRestScale.y * PanelHiddenScale;
        return new Vector2(parent.rect.center.x, parent.rect.yMin - topAtHiddenScale - PanelBottomPadding)
            - anchorOrigin;
    }

    private void FinishPanelTransition(bool visible)
    {
        m_PanelTween = null;
        m_PanelClosing = false;
        if (!visible)
            m_Panel.gameObject.SetActive(false);

        m_Panel.anchoredPosition = m_PanelRestPosition;
        m_Panel.localScale = m_PanelRestScale;
        m_PanelGroup.interactable = true;
        m_PanelGroup.blocksRaycasts = true;
    }

    public void SwitchMapPanel(bool is_enabled)
    {
        m_MapUI.gameObject.SetActive(is_enabled);
    }

    public void TogglePauseMenu()
    {
        m_PauseMenu.gameObject.SetActive(!m_PauseMenu.gameObject.activeSelf);
    }

    public bool AnyPanelOpen()
    {
        return m_MapUI.gameObject.activeSelf || m_PauseMenu.gameObject.activeSelf || m_InvestigationUI.gameObject.activeSelf;
    }
}
