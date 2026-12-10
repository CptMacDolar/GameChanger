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

    [SerializeField] private Sprite m_BookOpenIcon;
    [SerializeField] private Sprite m_BookClosedIcon;
    [SerializeField] private Image m_BookIconImage;

    [Header("Investigation Popup")]
    [SerializeField] private InvestigationManager m_InvestigationManager;
    [SerializeField] private RectTransform m_InvestigationPopup;
    [SerializeField] private UnityEngine.UI.Button m_PopupButton;
    [SerializeField] private TMP_Text m_PopupText;
    [SerializeField, TextArea] private string m_CluePopupText = "Znalazłeś nową wskazówkę";
    [SerializeField, TextArea] private string m_PicturePopupText = "Znalazłeś nowe zdjęcie";
    [SerializeField, TextArea] private string m_MixedPopupText = "Znalazłeś nowe wskazówki i zdjęcia";
    [SerializeField, Min(0f)] private float m_PopupShowDuration = 0.32f;
    [SerializeField, Min(0f)] private float m_PopupHideDuration = 0.20f;

    [Header("Panel Transitions")]
    [SerializeField, Min(0f)] private float m_PanelOpenDuration = 0.42f;
    [SerializeField, Min(0f)] private float m_PanelCloseDuration = 0.30f;

    [SerializeField] private MainMenu m_PauseMenu;
    [SerializeField] private CutsceneDialogueController m_OpenCutscene;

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
    private PanelTransition m_InvestigationPanel;
    private PanelTransition m_MapPanel;
    private PanelTransition m_PausePanel;

    private sealed class PanelTransition
    {
        public readonly RectTransform Rect;
        public readonly CanvasGroup Group;
        public readonly Vector2 RestPosition;
        public readonly Vector3 RestScale;
        public SimpleTween Tween;
        public bool Closing;

        public bool IsActive => Rect.gameObject.activeSelf;
        public bool WantsToBeVisible => IsActive && !Closing;

        public PanelTransition(RectTransform rect)
        {
            Rect = rect;
            Group = rect.TryGetComponent(out CanvasGroup group) ? group : rect.gameObject.AddComponent<CanvasGroup>();
            RestPosition = rect.anchoredPosition;
            RestScale = rect.localScale;
        }
    }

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
            m_InvestigationPanel = new PanelTransition((RectTransform)m_InvestigationUI.transform);
        if (m_MapUI != null)
            m_MapPanel = new PanelTransition((RectTransform)m_MapUI.transform);
        if (m_PauseMenu != null)
            m_PausePanel = new PanelTransition((RectTransform)m_PauseMenu.transform);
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
            m_PopupContents = PopupContents.None;
            HidePopup();
        }

        CompletePanelTransition(m_InvestigationPanel);
        CompletePanelTransition(m_MapPanel);
        CompletePanelTransition(m_PausePanel);
    }

    private void OnClueAdded() => NotifyCollected(PopupContents.Clue);
    private void OnPictureAdded() => NotifyCollected(PopupContents.Picture);

    private void NotifyCollected(PopupContents collected)
    {
        if (m_InvestigationPopup.gameObject.activeSelf && !m_PopupButton.interactable)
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
    }

    private void LateUpdate()
    {
        if (m_PopupContents == PopupContents.None)
            return;

        bool popupVisible = m_InvestigationPopup.gameObject.activeSelf;
        if (popupVisible && !m_PopupButton.interactable)
            return;

        GameManager gameManager = GameManager.Instance;
        DialogueWithChoiceManager dialogue = gameManager != null ? gameManager.DialogueWithChoiceManager : null;
        if (dialogue != null && dialogue.IsActive)
        {
            if (popupVisible)
                HidePopup();
            return;
        }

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
            .OnComplete(() => SetInvestigationPanelVisible(true));
    }

    private void HidePopup()
    {
        m_PopupTween?.Kill();
        m_PopupTween = null;
        if (m_PopupGroup != null)
            m_InvestigationPopup.gameObject.SetActive(false);
    }

    public void ToggleInvestigationPanel()
    {
        if (m_InvestigationPanel != null)
            SetInvestigationPanelVisible(!m_InvestigationPanel.WantsToBeVisible);
    }

    private void SetInvestigationPanelVisible(bool visible)
    {
        if (visible)
        {
            m_PopupContents = PopupContents.None;
            HidePopup();
        }

        SetPanelVisible(m_InvestigationPanel, visible);
        if (m_InvestigationPanel != null && m_BookIconImage != null)
            m_BookIconImage.sprite = m_InvestigationPanel.WantsToBeVisible ? m_BookOpenIcon : m_BookClosedIcon;
    }

    private void SetPanelVisible(PanelTransition panel, bool visible)
    {
        if (panel == null || !isActiveAndEnabled || visible == panel.WantsToBeVisible)
            return;

        panel.Tween?.Kill();
        panel.Closing = !visible;
        RectTransform rect = panel.Rect;
        bool openingFromHidden = !panel.IsActive;
        panel.Group.interactable = false;
        panel.Group.blocksRaycasts = false;

        Canvas.ForceUpdateCanvases();
        Vector3 hiddenScale = panel.RestScale * PanelHiddenScale;
        Vector2 hiddenPosition = GetHiddenPanelPosition(rect, rect.rect.yMax, hiddenScale.y);
        if (openingFromHidden)
        {
            rect.anchoredPosition = hiddenPosition;
            rect.localScale = hiddenScale;
            rect.gameObject.SetActive(true);
        }

        if (panel != m_InvestigationPanel)
        {
            // The pause menu background can extend above the panel's own rectangle.
            float top = RectTransformUtility.CalculateRelativeRectTransformBounds(rect, rect).max.y;
            hiddenPosition = GetHiddenPanelPosition(rect, top, hiddenScale.y);
            if (openingFromHidden)
                rect.anchoredPosition = hiddenPosition;
        }

        Vector2 startPosition = rect.anchoredPosition;
        Vector3 startScale = rect.localScale;
        Vector2 endPosition = visible ? panel.RestPosition : hiddenPosition;
        Vector3 endScale = visible ? panel.RestScale : hiddenScale;
        float duration = visible ? m_PanelOpenDuration : m_PanelCloseDuration;

        panel.Tween = SimpleTween.Value(this, rect, 0f, 1f, duration, progress =>
            {
                rect.anchoredPosition = Vector2.LerpUnclamped(startPosition, endPosition, progress);
                rect.localScale = Vector3.LerpUnclamped(startScale, endScale, progress);
            })
            .SetEase(visible ? TweenEase.OutQuad : TweenEase.InQuad)
            .SetUpdate(true)
            .OnComplete(() => FinishPanelTransition(panel, visible));
    }

    private static Vector2 GetHiddenPanelPosition(RectTransform rect, float top, float hiddenScaleY)
    {
        var parent = (RectTransform)rect.parent;
        Vector2 anchorOrigin = (Vector2)rect.localPosition - rect.anchoredPosition;
        return new Vector2(parent.rect.center.x, parent.rect.yMin - top * hiddenScaleY - PanelBottomPadding)
            - anchorOrigin;
    }

    private static void CompletePanelTransition(PanelTransition panel)
    {
        if (panel?.Tween == null)
            return;

        panel.Tween.Kill();
        FinishPanelTransition(panel, !panel.Closing);
    }

    private static void FinishPanelTransition(PanelTransition panel, bool visible)
    {
        panel.Tween = null;
        panel.Closing = false;
        if (!visible)
            panel.Rect.gameObject.SetActive(false);

        panel.Rect.anchoredPosition = panel.RestPosition;
        panel.Rect.localScale = panel.RestScale;
        panel.Group.interactable = true;
        panel.Group.blocksRaycasts = true;
    }

    public void SwitchMapPanel(bool is_enabled)
    {
        SetPanelVisible(m_MapPanel, is_enabled);
    }

    public void TogglePauseMenu()
    {
        if (m_PausePanel != null)
            SetPanelVisible(m_PausePanel, !m_PausePanel.WantsToBeVisible);
    }

    public void ClosePauseMenu()
    {
        SetPanelVisible(m_PausePanel, false);
    }

    public bool AnyPanelOpen()
    {
        return m_MapPanel?.IsActive == true || m_PausePanel?.IsActive == true ||
            m_InvestigationPanel?.IsActive == true || m_OpenCutscene?.gameObject.activeSelf == true;
    }
}
