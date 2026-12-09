using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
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
    [SerializeField] private TMP_Dropdown m_HypothesisDropdown;
    [SerializeField] private TMP_Text m_HypothesisDescription;
    [SerializeField] private DraggablePicture m_PicturePrefab;
    [SerializeField, Tooltip("Optional container inside the board. Leave empty to place pictures directly on the board.")]
    private RectTransform m_PicturesRoot;
    [SerializeField] private Vector2 m_PictureSpacing = new Vector2(130f, 130f);
    [SerializeField, Min(1)] private int m_PictureColumns = 6;
    [SerializeField] private Vector2 m_PictureStartOffset = new Vector2(80f, 80f);

    [Header("Visual feedback (optional: animations, sounds, panels)")]
    [SerializeField] private UnityEvent m_OnCorrectArrangement = new UnityEvent();
    [SerializeField] private UnityEvent m_OnIncorrectArrangement = new UnityEvent();

    private PictureSlot[] m_Slots = new PictureSlot[0];
    private readonly List<InvestigationManager.SlotState> m_SlotStates = new List<InvestigationManager.SlotState>();
    private InvestigationManager m_SubscribedManager;
    private bool m_Started;
    private RectTransform m_ClueBackdrop;
    private bool m_ArrangementDirty;
    private readonly Dictionary<InvestigationPictureData, DraggablePicture> m_PictureViews =
        new Dictionary<InvestigationPictureData, DraggablePicture>();
    private int m_DisplayedHypothesisRevision = -1;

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
            m_SubscribedManager.OnArrangementChecked += ShowResult;
            m_SubscribedManager.OnClueAdded.AddListener(RefreshClues);
            m_SubscribedManager.OnPictureAdded.AddListener(OnCollectedPictureAdded);
            m_SubscribedManager.OnHypothesisChanged += OnHypothesisChanged;
        }

        RefreshSlots();
        RefreshHypothesisOptions();
        foreach (ClueUI clue in m_CollectedClues)
            if (clue != null)
                clue.Clicked += ShowZoomedClue;
        RefreshClues();
        RefreshPictures(m_InvestigationManager != null &&
            m_DisplayedHypothesisRevision != m_InvestigationManager.HypothesisRevision);
        if (m_CheckAutomatically)
            CheckArrangement();
    }

    private void Unbind()
    {
        CloseZoomedClue();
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
        if (m_HypothesisDropdown != null)
            m_HypothesisDropdown.onValueChanged.RemoveListener(OnHypothesisDropdownChanged);
        m_SubscribedManager = null;
    }

    private void RefreshHypothesisOptions()
    {
        if (m_HypothesisDropdown != null)
        {
            m_HypothesisDropdown.onValueChanged.RemoveListener(OnHypothesisDropdownChanged);
            var options = new List<string> { "Wybierz hipotezę" };
            if (m_InvestigationManager != null)
                foreach (InvestigationHypothesisData hypothesis in m_InvestigationManager.Hypotheses)
                    options.Add(hypothesis != null ? hypothesis.Title : "Brak hipotezy");
            m_HypothesisDropdown.ClearOptions();
            m_HypothesisDropdown.AddOptions(options);
            m_HypothesisDropdown.onValueChanged.AddListener(OnHypothesisDropdownChanged);
        }
        RefreshHypothesisSelection();
    }

    private void RefreshHypothesisSelection()
    {
        InvestigationHypothesisData selected = m_InvestigationManager != null ? m_InvestigationManager.SelectedHypothesis : null;
        if (m_HypothesisDescription != null)
        {
            m_HypothesisDescription.richText = false;
            m_HypothesisDescription.text = selected != null ? selected.Description : "Wybierz hipotezę, aby ułożyć zdjęcia.";
        }
        if (m_HypothesisDropdown == null)
            return;
        int value = 0;
        if (m_InvestigationManager != null && selected != null)
            for (int i = 0; i < m_InvestigationManager.Hypotheses.Count; i++)
                if (m_InvestigationManager.Hypotheses[i] == selected)
                {
                    value = i + 1;
                    break;
                }
        m_HypothesisDropdown.SetValueWithoutNotify(value);
    }

    private void OnHypothesisDropdownChanged(int value)
    {
        if (m_InvestigationManager == null)
            return;
        if (value == 0)
            m_InvestigationManager.ClearHypothesis();
        else if (!m_InvestigationManager.SelectHypothesis(value - 1))
            RefreshHypothesisSelection();
    }

    // Alternative to a dropdown: wire two buttons to SelectHypothesis(0) and (1).
    public void SelectHypothesis(int index)
    {
        if (m_InvestigationManager != null)
            m_InvestigationManager.SelectHypothesis(index);
    }

    private void OnHypothesisChanged()
    {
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
                {
                    view.gameObject.SetActive(false);
                    Destroy(view.gameObject);
                }
            m_PictureViews.Clear();
        }

        m_DisplayedHypothesisRevision = m_InvestigationManager.HypothesisRevision;
        if (m_InvestigationManager.Hypotheses.Count == 0)
            return; // Keep existing manually configured boards working.

        List<InvestigationPictureData> available = m_InvestigationManager.GetAvailablePictures();
        var existingPictures = m_Board.GetComponentsInChildren<DraggablePicture>(true);
        foreach (DraggablePicture view in existingPictures)
        {
            if (m_PictureViews.ContainsValue(view))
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
            
            var rect = (RectTransform)view.transform;
            // Vector2 point = m_Board.rect.min + m_PictureStartOffset + new Vector2(
            //     (i % Mathf.Max(1, m_PictureColumns)) * m_PictureSpacing.x,
            //     (i / Mathf.Max(1, m_PictureColumns)) * m_PictureSpacing.y);
            Vector2 point = new Vector2(
                Random.Range(-root.rect.width / 2, root.rect.width / 2),
                Random.Range(-root.rect.height / 2, root.rect.height / 2));
            
            rect.position = m_PicturesRoot.TransformPoint(point);
            rect.rotation = Quaternion.Euler(0, 0, Random.Range(-20, 20));
        }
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

    private void ShowZoomedClue(ClueData clue)
    {
        if (m_ZoomedClue == null)
            return;

        if (m_ClueBackdrop == null)
        {
            var backdrop = new GameObject("Clue Zoom Backdrop", typeof(RectTransform), typeof(Image), typeof(Button));
            m_ClueBackdrop = (RectTransform)backdrop.transform;
            m_ClueBackdrop.SetParent(m_ZoomedClue.transform.parent, false);
            m_ClueBackdrop.anchorMin = Vector2.zero;
            m_ClueBackdrop.anchorMax = Vector2.one;
            m_ClueBackdrop.offsetMin = Vector2.zero;
            m_ClueBackdrop.offsetMax = Vector2.zero;

            Image image = backdrop.GetComponent<Image>();
            image.color = Color.clear;
            image.canvasRenderer.cullTransparentMesh = false;

            Button button = backdrop.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(CloseZoomedClue);
        }

        m_ClueBackdrop.SetAsLastSibling();
        m_ZoomedClue.transform.SetAsLastSibling();
        m_ZoomedClue.FillClueData(clue);
        m_ClueBackdrop.gameObject.SetActive(true);
        m_ZoomedClue.gameObject.SetActive(true);
    }

    private void CloseZoomedClue()
    {
        if (m_ZoomedClue != null)
            m_ZoomedClue.gameObject.SetActive(false);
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
            text.Append("Źródło: ").AppendLine(clue.Source != null ? clue.Source.SourceName : "nieznane");
            if (clue.Source != null && !string.IsNullOrWhiteSpace(clue.Source.Description))
                text.AppendLine(clue.Source.Description);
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

        if (result.IsCorrect)
            m_OnCorrectArrangement?.Invoke();
        else if (result.Status == InvestigationManager.ArrangementStatus.Incorrect)
            m_OnIncorrectArrangement?.Invoke();
    }
}
