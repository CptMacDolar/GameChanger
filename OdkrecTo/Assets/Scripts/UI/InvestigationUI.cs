using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InvestigationUI : MonoBehaviour
{
    [SerializeField] private InvestigationManager m_InvestigationManager;
    [SerializeField, Tooltip("If empty, uses this panel. Slots must be children of this board.")]
    private RectTransform m_Board;
    [SerializeField] private bool m_CheckAutomatically = true;
    [SerializeField, Tooltip("Optional label for the check result.")]
    private TMP_Text m_ResultText;

    [Header("Collected information")]
    [SerializeField] private List<ClueUI>  m_CollectedClues = new List<ClueUI>();
    [SerializeField] private ClueUI m_ZoomedClue;
    [SerializeField, Min(0f)] private float m_ClueZoomInDuration = 0.25f;
    [SerializeField, Min(0f)] private float m_ClueZoomOutDuration = 0.2f;
    [SerializeField] private UnityEngine.UI.Button m_ChangeHypothesisButton;
    [SerializeField] private TMP_Text m_HypothesisDescription;
    [SerializeField] private Image m_Thesis;
    [SerializeField] private DraggablePicture m_PicturePrefab;
    [SerializeField, Tooltip("Optional container inside the board. Leave empty to place pictures directly on the board.")]
    private RectTransform m_PicturesRoot;
    [SerializeField]
    private List<RectTransform> m_PictureSpawnPos = new List<RectTransform>();
    [SerializeField, Min(0f)] private float m_PictureSpawnDuration = 0.35f;
    [SerializeField, Min(0f)] private float m_PictureDespawnDuration = 0.25f;

    [Header("Visual feedback (optional: animations, sounds, panels)")]
    [SerializeField] private Image m_CorrectOrder;
    [SerializeField] private Image m_WrongOrder;
    [SerializeField] private UnityEvent m_OnCorrectArrangement = new UnityEvent();
    [SerializeField] private UnityEvent m_OnIncorrectArrangement = new UnityEvent();

    [Header("Confirmation")]
    [SerializeField] private CanvasGroup m_ConfirmationWindow;
    [SerializeField, Min(0f)] private float m_ConfirmationShowDelay = 0.2f;
    [SerializeField, Min(0f)] private float m_ConfirmationFadeInDuration = 0.25f;
    [SerializeField, Min(0f)] private float m_ConfirmationFadeOutDuration = 0.2f;
    [SerializeField] private UnityEngine.UI.Image m_FinalPicture;
    [SerializeField] private GameObject m_ConfirmationProgress;
    [SerializeField] private RectTransform m_ConfirmationProgressFill;
    [SerializeField, Min(0.1f)] private float m_ConfirmationHoldSeconds = 1f;
    [SerializeField] private UnityEvent<InvestigationHypothesisData> m_OnCutsceneRequested = new();

    [Header("Final picture shake")]
    [SerializeField] private bool m_ShakeEnabled = true;
    [SerializeField, Min(0f), Tooltip("Oscillations per second.")]
    private float m_ShakeFrequency = 8f;
    [SerializeField, Min(0f), Tooltip("Rotation amplitude in degrees at the start of the hold.")]
    private float m_ShakeStartAngle = 0.2f;
    [SerializeField, Min(0f), Tooltip("Rotation amplitude in degrees at the end of the hold.")]
    private float m_ShakeEndAngle = 1f;

    private bool m_ConfirmationRequested;
    private Coroutine m_ConfirmationDelay;
    private SimpleTween m_ConfirmationFade;
    private Coroutine m_ConfirmationHold;
    private RectTransform m_ShakingPicture;
    private Quaternion m_PictureRestRotation;
    private int m_ConfirmationPointerId;
    private bool m_CutsceneRequested;
    private PictureSlot[] m_Slots = new PictureSlot[0];
    private readonly List<InvestigationManager.SlotState> m_SlotStates = new List<InvestigationManager.SlotState>();
    private InvestigationManager m_SubscribedManager;
    private bool m_Started;
    private Button m_ClueBackdrop;
    private RectTransform m_ClueZoomSource;
    private Vector3 m_ClueZoomRestPosition;
    private Vector3 m_ClueZoomRestScale;
    private SimpleTween m_ClueZoomTween;
    private bool m_ArrangementDirty;
    private readonly Dictionary<InvestigationPictureData, DraggablePicture> m_PictureViews =
        new Dictionary<InvestigationPictureData, DraggablePicture>();
    private readonly Dictionary<DraggablePicture, (SimpleTween Tween, System.Action Finish)> m_PictureTransitions =
        new Dictionary<DraggablePicture, (SimpleTween, System.Action)>();
    private int m_DisplayedHypothesisRevision = -1;

    private const float ClueZoomCollapsedScale = 0.25f;

    private void Awake()
    {
        if (m_ZoomedClue == null)
            return;

        var zoomed = (RectTransform)m_ZoomedClue.transform;
        m_ClueZoomRestPosition = zoomed.anchoredPosition3D;
        m_ClueZoomRestScale = zoomed.localScale;
    }

    private void Start()
    {
        m_Started = true;
        Bind();
    }

    private void OnEnable()
    {
        if (m_Started)
            Bind();
    }

    private void OnDisable()
    {
        Unbind();
        foreach (var transition in m_PictureTransitions.Values)
        {
            transition.Tween.Kill();
            transition.Finish();
        }
        m_PictureTransitions.Clear();

        m_ConfirmationRequested = false;
        StopConfirmationTransition();
        HideConfirmation();
    }

    private void Bind()
    {
        Unbind();
        if (m_InvestigationManager == null && GameManager.Instance != null)
            m_InvestigationManager = GameManager.Instance.InvestigationManager;
        if (m_Board == null)
            m_Board = transform as RectTransform;

        m_SubscribedManager = m_InvestigationManager;
        if (m_SubscribedManager != null)
        {
            if (m_SubscribedManager.SelectedHypothesis == null)
                m_SubscribedManager.SelectNextHypothesis();
            m_SubscribedManager.OnArrangementChecked += ShowResult;
            m_SubscribedManager.OnClueAdded.AddListener(RefreshClues);
            m_SubscribedManager.OnPictureAdded.AddListener(OnCollectedPictureAdded);
            m_SubscribedManager.OnHypothesisChanged += OnHypothesisChanged;
        }

        RefreshSlots();
        if (m_ChangeHypothesisButton != null)
            m_ChangeHypothesisButton.onClick.AddListener(ChangeHypothesis);
        RefreshHypothesisSelection();
        foreach (ClueUI clue in m_CollectedClues)
            if (clue != null)
                clue.Clicked += ShowZoomedClue;
        RefreshClues();
        bool hypothesisChanged = m_InvestigationManager != null &&
            m_DisplayedHypothesisRevision != m_InvestigationManager.HypothesisRevision;
        if (hypothesisChanged)
            ResetConfirmation();
        RefreshPictures(hypothesisChanged);
        if (m_CheckAutomatically)
            CheckArrangement();
    }

    private void Unbind()
    {
        HideZoomedClue();
        foreach (ClueUI clue in m_CollectedClues)
            if (clue != null)
                clue.Clicked -= ShowZoomedClue;
        foreach (PictureSlot slot in m_Slots)
            if (slot != null)
                slot.OnPictureChanged -= OnPictureChanged;
        if (m_SubscribedManager != null)
        {
            m_SubscribedManager.OnArrangementChecked -= ShowResult;
            m_SubscribedManager.OnClueAdded.RemoveListener(RefreshClues);
            m_SubscribedManager.OnPictureAdded.RemoveListener(OnCollectedPictureAdded);
            m_SubscribedManager.OnHypothesisChanged -= OnHypothesisChanged;
        }
        if (m_ChangeHypothesisButton != null)
            m_ChangeHypothesisButton.onClick.RemoveListener(ChangeHypothesis);
        CancelConfirmationHold();
        m_SubscribedManager = null;
    }

    private void RefreshHypothesisSelection()
    {
        InvestigationHypothesisData selected = m_InvestigationManager != null
            ? m_InvestigationManager.SelectedHypothesis
            : null;
        if (m_HypothesisDescription != null)
        {
            m_HypothesisDescription.richText = false;
            m_HypothesisDescription.text = selected != null ? selected.Description : "Brak dostępnych hipotez.";
            m_Thesis.sprite = selected.ThesisPicture;
            m_Thesis.SetNativeSize();
        }

        if (m_ChangeHypothesisButton == null)
            return;

        m_ChangeHypothesisButton.interactable = false;
        if (m_InvestigationManager != null)
            foreach (InvestigationHypothesisData hypothesis in m_InvestigationManager.Hypotheses)
                if (hypothesis != null && hypothesis != selected)
                {
                    m_ChangeHypothesisButton.interactable = true;
                    break;
                }
    }

    public void ChangeHypothesis()
    {
        if (m_InvestigationManager != null)
            m_InvestigationManager.SelectNextHypothesis();
    }

    public void SelectHypothesis(int index)
    {
        if (m_InvestigationManager != null)
            m_InvestigationManager.SelectHypothesis(index);
    }

    private void OnHypothesisChanged()
    {
        ResetConfirmation();
        RefreshHypothesisSelection();
        RefreshPictures(true);
        m_ArrangementDirty = true;
    }

    private void OnCollectedPictureAdded()
    {
        // Add newly collected pictures without moving those already arranged.
        RefreshPictures(false);
        m_ArrangementDirty = true;
    }

    private void RefreshPictures(bool resetArrangement)
    {
        if (m_InvestigationManager == null || m_Board == null)
            return;

        if (resetArrangement)
        {
            foreach (DraggablePicture view in m_PictureViews.Values)
                if (view != null)
                    DespawnPicture(view);
            m_PictureViews.Clear();
        }

        m_DisplayedHypothesisRevision = m_InvestigationManager.HypothesisRevision;
        if (m_InvestigationManager.Hypotheses.Count == 0)
            return; // Keep existing manually configured boards working.

        List<InvestigationPictureData> available = m_InvestigationManager.GetAvailablePictures();
        var existingPictures = m_Board.GetComponentsInChildren<DraggablePicture>(true);
        foreach (DraggablePicture view in existingPictures)
        {
            if (m_PictureViews.ContainsValue(view) || m_PictureTransitions.ContainsKey(view))
                continue;
            // Scene placeholders are replaced by the selected hypothesis's collected photos.
            view.gameObject.SetActive(false);
        }

        if (m_PicturePrefab == null || available.Count == 0)
        {
            if (m_PicturePrefab == null && available.Count > 0)
                Debug.LogWarning("Assign the DraggablePicture prefab on InvestigationUI to display collected pictures.", this);
            return;
        }

        RectTransform root = m_PicturesRoot != null ? m_PicturesRoot : m_Board;
        if (root != m_Board && !root.IsChildOf(m_Board))
        {
            Debug.LogWarning("Pictures Root must be inside the board. Using the board instead.", this);
            root = m_Board;
        }
        for (int i = 0; i < available.Count; i++)
        {
            InvestigationPictureData picture = available[i];
            if (m_PictureViews.TryGetValue(picture, out DraggablePicture existing) && existing != null)
                continue;

            DraggablePicture view = Instantiate(m_PicturePrefab, root);
            view.name = string.IsNullOrWhiteSpace(picture.PictureName) ? picture.name : picture.PictureName;
            view.Initialize(picture, m_Board);
            view.gameObject.SetActive(true);
            m_PictureViews[picture] = view;

            RectTransform spawn = m_PictureSpawnPos.Count > 0
                ? m_PictureSpawnPos[Mathf.Min(i, m_PictureSpawnPos.Count - 1)]
                : null;
            SpawnPicture(view, spawn);
        }
    }

    private void SpawnPicture(DraggablePicture view, RectTransform spawn)
    {
        Transform picture = view.transform;
        if (spawn != null)
            picture.SetPositionAndRotation(spawn.position, spawn.rotation);

        if (m_ChangeHypothesisButton == null || m_PictureSpawnDuration <= 0f)
            return;

        Vector3 endPosition = picture.localPosition;
        Vector3 endScale = picture.localScale;
        picture.position = GetPictureTransitionOrigin();
        picture.localScale = Vector3.zero;
        TweenPicture(view, endPosition, endScale, m_PictureSpawnDuration, despawning: false);
    }

    private void DespawnPicture(DraggablePicture view)
    {
        if (m_PictureTransitions.Remove(view, out var previous))
            previous.Tween.Kill();

        if (m_ChangeHypothesisButton == null || m_PictureDespawnDuration <= 0f)
        {
            view.gameObject.SetActive(false);
            Destroy(view.gameObject);
            return;
        }

        Vector3 endPosition = view.transform.parent.InverseTransformPoint(GetPictureTransitionOrigin());
        TweenPicture(view, endPosition, Vector3.zero, m_PictureDespawnDuration, despawning: true);
    }

    private Vector3 GetPictureTransitionOrigin()
    {
        var button = (RectTransform)m_ChangeHypothesisButton.transform;
        return button.TransformPoint(button.rect.center);
    }

    private void TweenPicture(DraggablePicture view, Vector3 endPosition, Vector3 endScale, float duration,
        bool despawning)
    {
        Transform picture = view.transform;
        Vector3 startPosition = picture.localPosition;
        Vector3 startScale = picture.localScale;
        bool wasEnabled = view.enabled;
        Graphic graphic = view.GetComponent<Graphic>();
        bool wasRaycastTarget = graphic != null && graphic.raycastTarget;

        // Disabling the drag handler frees its slot and suspends the board bounds check.
        view.enabled = false;
        if (graphic != null)
            graphic.raycastTarget = false;

        void Finish()
        {
            if (view == null)
                return;

            if (despawning)
            {
                view.gameObject.SetActive(false);
                Destroy(view.gameObject);
                return;
            }

            picture.localPosition = endPosition;
            picture.localScale = endScale;
            if (graphic != null)
                graphic.raycastTarget = wasRaycastTarget;
            view.enabled = wasEnabled;
        }

        SimpleTween tween = SimpleTween.Value(this, view, 0f, 1f, duration, progress =>
            {
                picture.localPosition = Vector3.LerpUnclamped(startPosition, endPosition, progress);
                picture.localScale = Vector3.LerpUnclamped(startScale, endScale, progress);
            })
            .SetEase(despawning ? TweenEase.InQuad : TweenEase.OutQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                m_PictureTransitions.Remove(view);
                Finish();
            });
        m_PictureTransitions.Add(view, (tween, Finish));
    }

    private void RefreshClues()
    {
        IReadOnlyList<ClueData> clues = m_InvestigationManager != null ? m_InvestigationManager.GetClues() : null;
        for (int i = 0; i < m_CollectedClues.Count; i++)
        {
            ClueUI view = m_CollectedClues[i];
            if (view == null)
                continue;

            ClueData clue = clues != null && i < clues.Count ? clues[i] : null;
            if (clue != null)
                view.FillClueData(clue);
            view.gameObject.SetActive(clue != null);
        }
    }

    private void ShowZoomedClue(ClueUI source, ClueData clue)
    {
        if (m_ZoomedClue == null || m_ZoomedClue.gameObject.activeSelf)
            return;

        var zoomed = (RectTransform)m_ZoomedClue.transform;
        if (m_ClueBackdrop == null)
        {
            var backdrop = new GameObject("Clue Zoom Backdrop", typeof(RectTransform), typeof(Image), typeof(Button));
            var backdropRect = (RectTransform)backdrop.transform;
            backdropRect.SetParent(zoomed.parent, false);
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Image image = backdrop.GetComponent<Image>();
            image.color = Color.clear;
            image.canvasRenderer.cullTransparentMesh = false;

            m_ClueBackdrop = backdrop.GetComponent<Button>();
            m_ClueBackdrop.transition = Selectable.Transition.None;
            m_ClueBackdrop.navigation = new Navigation { mode = Navigation.Mode.None };
            m_ClueBackdrop.onClick.AddListener(CloseZoomedClue);
        }

        m_ClueZoomSource = (RectTransform)source.transform;
        m_ClueBackdrop.transform.SetAsLastSibling();
        zoomed.SetAsLastSibling();
        m_ZoomedClue.FillClueData(clue);
        m_ClueBackdrop.interactable = true;
        m_ClueBackdrop.gameObject.SetActive(true);
        m_ZoomedClue.gameObject.SetActive(true);
        zoomed.anchoredPosition3D = GetCollapsedCluePosition(zoomed);
        zoomed.localScale = m_ClueZoomRestScale * ClueZoomCollapsedScale;
        TweenZoomedClue(zoomed, m_ClueZoomRestPosition, m_ClueZoomRestScale, closing: false);
    }

    private void CloseZoomedClue()
    {
        if (m_ZoomedClue == null || !m_ClueBackdrop.interactable)
            return;

        m_ClueBackdrop.interactable = false;
        var zoomed = (RectTransform)m_ZoomedClue.transform;
        TweenZoomedClue(zoomed, GetCollapsedCluePosition(zoomed),
            m_ClueZoomRestScale * ClueZoomCollapsedScale, closing: true);
    }

    private Vector3 GetCollapsedCluePosition(RectTransform zoomed)
    {
        if (m_ClueZoomSource == null)
            return m_ClueZoomRestPosition;

        Vector3 sourceCenter = m_ClueZoomSource.TransformPoint(m_ClueZoomSource.rect.center);
        Vector3 sourceInParent = zoomed.parent.InverseTransformPoint(sourceCenter);
        return zoomed.anchoredPosition3D + (sourceInParent - zoomed.localPosition);
    }

    private void TweenZoomedClue(RectTransform zoomed, Vector3 endPosition, Vector3 endScale, bool closing)
    {
        m_ClueZoomTween?.Kill();
        Vector3 startPosition = zoomed.anchoredPosition3D;
        Vector3 startScale = zoomed.localScale;
        float duration = closing ? m_ClueZoomOutDuration : m_ClueZoomInDuration;

        m_ClueZoomTween = SimpleTween.Value(this, zoomed, 0f, 1f, duration, progress =>
            {
                zoomed.anchoredPosition3D = Vector3.LerpUnclamped(startPosition, endPosition, progress);
                zoomed.localScale = Vector3.LerpUnclamped(startScale, endScale, progress);
            })
            .SetEase(closing ? TweenEase.InQuad : TweenEase.OutQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                m_ClueZoomTween = null;
                if (closing)
                    HideZoomedClue();
            });
    }

    private void HideZoomedClue()
    {
        m_ClueZoomTween?.Kill();
        m_ClueZoomTween = null;
        m_ClueZoomSource = null;
        if (m_ZoomedClue != null)
        {
            m_ZoomedClue.gameObject.SetActive(false);
            var zoomed = (RectTransform)m_ZoomedClue.transform;
            zoomed.anchoredPosition3D = m_ClueZoomRestPosition;
            zoomed.localScale = m_ClueZoomRestScale;
        }

        if (m_ClueBackdrop != null)
            m_ClueBackdrop.gameObject.SetActive(false);
    }

    public static string BuildClueText(IReadOnlyList<ClueData> clues)
    {
        var text = new StringBuilder();
        if (clues == null)
            return "";
        foreach (ClueData clue in clues)
        {
            if (clue == null)
                continue;
            text.Append("• ").AppendLine(clue.ClueInformation);
            text.AppendLine();
        }
        return text.ToString();
    }

    // Call after adding or removing slots at runtime.
    public void RefreshSlots()
    {
        foreach (PictureSlot slot in m_Slots)
            if (slot != null)
                slot.OnPictureChanged -= OnPictureChanged;
        m_Slots = m_Board != null ? m_Board.GetComponentsInChildren<PictureSlot>(true) : new PictureSlot[0];
        if (isActiveAndEnabled)
            foreach (PictureSlot slot in m_Slots)
                slot.OnPictureChanged += OnPictureChanged;
    }

    private void OnPictureChanged()
    {
        // Check after the drop has finished, so feedback can safely close the panel.
        m_ArrangementDirty = true;
    }

    private void LateUpdate()
    {
        if (!m_ArrangementDirty)
            return;
        m_ArrangementDirty = false;
        if (m_CheckAutomatically)
            CheckArrangement();
    }

    // Can also be connected to a "Check" button with automatic checking disabled.
    public void CheckArrangement()
    {
        m_ArrangementDirty = false;
        if (m_InvestigationManager == null)
        {
            Debug.LogWarning("InvestigationUI needs an InvestigationManager reference.", this);
            return;
        }

        m_SlotStates.Clear();
        foreach (PictureSlot slot in m_Slots)
        {
            if (slot == null)
                continue;
            DraggablePicture picture = slot.Picture;
            m_SlotStates.Add(new InvestigationManager.SlotState(
                slot.SlotId, picture != null, picture != null ? picture.PictureData : null));
        }
        m_InvestigationManager.CheckArrangement(m_SlotStates);
    }

    private void ShowResult(InvestigationManager.ArrangementResult result)
    {
        if (m_ResultText != null)
        {
            switch (result.Status)
            {
                case InvestigationManager.ArrangementStatus.NotConfigured:
                    m_ResultText.text = "";
                    break;
                case InvestigationManager.ArrangementStatus.NoHypothesisSelected:
                    m_ResultText.text = "Najpierw wybierz hipotezę.";
                    break;
                case InvestigationManager.ArrangementStatus.InvalidConfiguration:
                    m_ResultText.text = "Zagadka nie jest jeszcze skonfigurowana.";
                    break;
                case InvestigationManager.ArrangementStatus.Incomplete:
                    m_ResultText.text = "Uzupełnij brakujące obrazki.";
                    break;
                case InvestigationManager.ArrangementStatus.Incorrect:
                    m_ResultText.text = "Sprawdź ułożenie obrazków.";
                    break;
                case InvestigationManager.ArrangementStatus.Correct:
                    m_ResultText.text = "Poprawne ułożenie!";
                    break;
            }
        }

        if (m_CorrectOrder != null)
            m_CorrectOrder.gameObject.SetActive(result.IsCorrect);
        if (m_WrongOrder != null)
            m_WrongOrder.gameObject.SetActive(result.Status == InvestigationManager.ArrangementStatus.Incorrect);

        if (result.IsCorrect)
        {
            ShowConfirmation();
            m_OnCorrectArrangement?.Invoke();
        }
        else
        {
            ResetConfirmation();
        }

        if (result.Status == InvestigationManager.ArrangementStatus.Incorrect)
            m_OnIncorrectArrangement?.Invoke();
    }

    private void ShowConfirmation()
    {
        InvestigationHypothesisData hypothesis = m_InvestigationManager.SelectedHypothesis;
        if (m_ConfirmationRequested || m_ConfirmationWindow == null || m_FinalPicture == null ||
            hypothesis == null || hypothesis.FinalPicture == null)
            return;

        m_ConfirmationRequested = true;
        StopConfirmationTransition();
        m_FinalPicture.sprite = hypothesis.FinalPicture;

        if (m_ConfirmationShowDelay > 0f)
        {
            HideConfirmation();
            m_ConfirmationDelay = StartCoroutine(WaitToShowConfirmation());
        }
        else
        {
            FadeInConfirmation();
        }
    }

    private IEnumerator WaitToShowConfirmation()
    {
        yield return new WaitForSecondsRealtime(m_ConfirmationShowDelay);
        m_ConfirmationDelay = null;
        FadeInConfirmation();
    }

    private void FadeInConfirmation()
    {
        m_ConfirmationWindow.gameObject.SetActive(true);
        m_ConfirmationWindow.blocksRaycasts = true;
        if (m_ConfirmationFadeInDuration <= 0f)
        {
            FinishShowingConfirmation();
            return;
        }

        m_ConfirmationFade = m_ConfirmationWindow.TweenFade(this, 1f, m_ConfirmationFadeInDuration)
            .SetUpdate(true)
            .OnComplete(FinishShowingConfirmation);
    }

    private void FinishShowingConfirmation()
    {
        m_ConfirmationFade = null;
        m_ConfirmationWindow.alpha = 1f;
        m_ConfirmationWindow.interactable = true;
    }

    private void ResetConfirmation()
    {
        m_CutsceneRequested = false;
        CloseConfirmation();
    }

    public void CloseConfirmation()
    {
        CancelConfirmationHold();
        if (!m_ConfirmationRequested)
            return;

        m_ConfirmationRequested = false;
        StopConfirmationTransition();
        m_ConfirmationWindow.interactable = false;
        m_ConfirmationWindow.blocksRaycasts = false;
        if (!isActiveAndEnabled || !m_ConfirmationWindow.gameObject.activeSelf ||
            m_ConfirmationWindow.alpha <= 0f || m_ConfirmationFadeOutDuration <= 0f)
        {
            HideConfirmation();
            return;
        }

        m_ConfirmationFade = m_ConfirmationWindow.TweenFade(this, 0f, m_ConfirmationFadeOutDuration)
            .SetUpdate(true)
            .OnComplete(HideConfirmation);
    }

    private void StopConfirmationTransition()
    {
        if (m_ConfirmationDelay != null)
        {
            StopCoroutine(m_ConfirmationDelay);
            m_ConfirmationDelay = null;
        }

        m_ConfirmationFade?.Kill();
        m_ConfirmationFade = null;
    }

    private void HideConfirmation()
    {
        m_ConfirmationFade = null;
        if (m_ConfirmationWindow == null)
            return;

        m_ConfirmationWindow.alpha = 0f;
        m_ConfirmationWindow.interactable = false;
        m_ConfirmationWindow.blocksRaycasts = false;
        m_ConfirmationWindow.gameObject.SetActive(false);
    }

    private bool CanConfirmHypothesis => m_ConfirmationWindow != null && m_ConfirmationWindow.isActiveAndEnabled &&
        m_ConfirmationWindow.interactable;

    public void BeginConfirmationHold(BaseEventData eventData)
    {
        if (eventData is not PointerEventData pointer || pointer.button != PointerEventData.InputButton.Left ||
            !isActiveAndEnabled || !CanConfirmHypothesis || m_ConfirmationHold != null || m_CutsceneRequested)
            return;

        m_ConfirmationPointerId = pointer.pointerId;
        m_ConfirmationHold = StartCoroutine(WaitForConfirmationHold());
    }

    public void ReleaseConfirmationHold(BaseEventData eventData)
    {
        if (eventData is PointerEventData pointer && pointer.button == PointerEventData.InputButton.Left)
            ExitConfirmationHold(pointer);
    }

    public void ExitConfirmationHold(BaseEventData eventData)
    {
        if (eventData is PointerEventData pointer && pointer.pointerId == m_ConfirmationPointerId)
            CancelConfirmationHold();
    }

    private void CancelConfirmationHold()
    {
        if (m_ConfirmationHold != null)
        {
            StopCoroutine(m_ConfirmationHold);
            m_ConfirmationHold = null;
        }

        RestoreFinalPictureRotation();
        if (m_ConfirmationProgress != null)
            m_ConfirmationProgress.SetActive(false);
    }

    private IEnumerator WaitForConfirmationHold()
    {
        float duration = Mathf.Max(0.1f, m_ConfirmationHoldSeconds);
        float startedAt = Time.unscaledTime;
        if (m_ShakeEnabled && m_FinalPicture != null)
        {
            m_ShakingPicture = m_FinalPicture.rectTransform;
            m_PictureRestRotation = m_ShakingPicture.localRotation;
        }

        SetConfirmationProgress(0f);
        if (m_ConfirmationProgress != null)
            m_ConfirmationProgress.SetActive(true);

        for (float elapsed = 0f; elapsed < duration; elapsed = Time.unscaledTime - startedAt)
        {
            float progress = elapsed / duration;
            SetConfirmationProgress(progress);
            if (m_ShakingPicture != null)
            {
                float phase = elapsed * m_ShakeFrequency * (2f * Mathf.PI);
                float amplitude = Mathf.Lerp(m_ShakeStartAngle, m_ShakeEndAngle, progress);
                float angle = Mathf.Sin(phase) * amplitude;
                m_ShakingPicture.localRotation = m_PictureRestRotation * Quaternion.Euler(0f, 0f, angle);
            }

            yield return null;
        }

        SetConfirmationProgress(1f);
        RestoreFinalPictureRotation();
        m_ConfirmationHold = null;
        PlayHypothesisCutscene();
    }

    private void RestoreFinalPictureRotation()
    {
        if (m_ShakingPicture != null)
            m_ShakingPicture.localRotation = m_PictureRestRotation;
        m_ShakingPicture = null;
    }

    private void SetConfirmationProgress(float progress)
    {
        if (m_ConfirmationProgressFill != null)
            m_ConfirmationProgressFill.localScale = new Vector3(progress, 1f, 1f);
    }

    public void PlayHypothesisCutscene()
    {
        if (m_CutsceneRequested || !CanConfirmHypothesis ||
            m_InvestigationManager == null || !m_InvestigationManager.LastArrangementResult.IsCorrect)
            return;

        InvestigationHypothesisData hypothesis = m_InvestigationManager.SelectedHypothesis;
        if (hypothesis == null)
            return;


        if(hypothesis.IsCorrect)
        {
            m_CutsceneRequested = true;
            m_OnCutsceneRequested.Invoke(hypothesis);
        }
        else
        {
            GameManager.Instance.OutOfTimeController.NewLoop();
        }
    }
}
