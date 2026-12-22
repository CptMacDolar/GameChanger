using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InvestigationManager : MonoBehaviour
{
    public enum SlotRequirement { AllowedPictures, AnyPicture, Empty }
    public enum ArrangementStatus { NotConfigured, InvalidConfiguration, Incomplete, Incorrect, Correct, NoHypothesisSelected }

    [Serializable]
    public class PlacementRule
    {
        public string SlotId;
        public SlotRequirement Requirement = SlotRequirement.AllowedPictures;
        [Tooltip("Accepted picture assets. One entry means an exact match; several entries allow alternatives.")]
        public List<InvestigationPictureData> AllowedPictures = new List<InvestigationPictureData>();
    }

    // A snapshot supplied by the UI. The manager has no dependency on UI components.
    public readonly struct SlotState
    {
        public string SlotId { get; }
        public bool IsOccupied { get; }
        public InvestigationPictureData Picture { get; }

        public SlotState(string slotId, bool isOccupied, InvestigationPictureData picture)
        {
            SlotId = slotId;
            IsOccupied = isOccupied;
            Picture = picture;
        }
    }

    public readonly struct ArrangementResult
    {
        public ArrangementStatus Status { get; }
        public int CorrectSlotCount { get; }
        public int RequiredSlotCount { get; }
        public bool IsCorrect => Status == ArrangementStatus.Correct;

        public ArrangementResult(ArrangementStatus status, int correctSlotCount, int requiredSlotCount)
        {
            Status = status;
            CorrectSlotCount = correctSlotCount;
            RequiredSlotCount = requiredSlotCount;
        }
    }

    [SerializeField, Tooltip("Only listed slots are checked. Assign picture assets to slot IDs independently of hierarchy order.")]
    private List<PlacementRule> m_PlacementRules = new List<PlacementRule>();

    [SerializeField, Tooltip("Configure the two hypotheses here. More can be added without changing code.")]
    private List<InvestigationHypothesisData> m_Hypotheses = new List<InvestigationHypothesisData>();

    public List<ClueData> AddCluesOnStart = new List<ClueData>();

#if UNITY_EDITOR
    [Header("Debug (Editor only)")]
    [SerializeField, Tooltip("Collect every ClueData and InvestigationPictureData asset in the project when entering Play Mode.")]
    private bool m_DebugGrantAllInformationOnStart;

    [ContextMenu("Debug/Grant All Clues And Pictures")]
    public void DebugGrantAllInformation()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Enter Play Mode first to grant all clues and pictures.", this);
            return;
        }

        // Search the project rather than only the current scene or selected hypothesis.
        var paths = new HashSet<string>(StringComparer.Ordinal);
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:ClueData"))
            paths.Add(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:InvestigationPictureData"))
            paths.Add(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));

        foreach (string path in paths)
            foreach (UnityEngine.Object asset in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset is ClueData clue)
                    AddClue(clue);
                else if (asset is InvestigationPictureData picture)
                    AddPicture(picture);
            }

        Debug.Log($"Investigation debug: {m_KnownClues.Count} clues and {m_KnownPictures.Count} pictures collected.", this);
    }
#endif

    private List<ClueData> m_KnownClues = new List<ClueData>();
    private readonly List<InvestigationPictureData> m_KnownPictures = new List<InvestigationPictureData>();
    public IReadOnlyList<InvestigationHypothesisData> Hypotheses => m_Hypotheses;
    public IReadOnlyList<InvestigationPictureData> KnownPictures => m_KnownPictures;
    public InvestigationHypothesisData SelectedHypothesis { get; private set; }
    public int HypothesisRevision { get; private set; }
    public UnityEvent OnClueAdded = new UnityEvent();
    public UnityEvent OnPictureAdded = new UnityEvent();
    public event Action OnHypothesisChanged;
    public UnityEvent OnInvestigationSolved = new UnityEvent();
    public event Action<ArrangementResult> OnArrangementChecked;
    public ArrangementResult LastArrangementResult { get; private set; }
    
    private void Start()
    { 
#if UNITY_EDITOR
        if (m_DebugGrantAllInformationOnStart)
            DebugGrantAllInformation();
#endif
        foreach (var clue in AddCluesOnStart)
        {
            if(clue == null) continue;
            AddClue(clue);
        }
    }

    public void AddClue(ClueData clueData)
    {
        if (clueData == null || m_KnownClues.Contains(clueData))
            return;
        m_KnownClues.Add(clueData);
        OnClueAdded?.Invoke();
    }
    
    public IReadOnlyList<ClueData> GetClues()
    {
        return m_KnownClues;
    }

    public void AddPicture(InvestigationPictureData picture)
    {
        if (picture == null || m_KnownPictures.Contains(picture))
            return;
        m_KnownPictures.Add(picture);
        OnPictureAdded?.Invoke();
    }

    public void SelectNextHypothesis()
    {
        int currentIndex = SelectedHypothesis != null ? m_Hypotheses.IndexOf(SelectedHypothesis) : -1;
        for (int offset = 1; offset <= m_Hypotheses.Count; offset++)
        {
            int index = (currentIndex + offset) % m_Hypotheses.Count;
            InvestigationHypothesisData candidate = m_Hypotheses[index];
            if (candidate == null || candidate == SelectedHypothesis)
                continue;

            SelectHypothesis(index);
            return;
        }
    }

    public bool SelectHypothesis(int index)
    {
        return index >= 0 && index < m_Hypotheses.Count && SelectHypothesis(m_Hypotheses[index]);
    }

    public bool SelectHypothesis(InvestigationHypothesisData hypothesis)
    {
        if (hypothesis == null || !m_Hypotheses.Contains(hypothesis))
            return false;
        SetHypothesis(hypothesis);
        return true;
    }

    public void ClearHypothesis()
    {
        SetHypothesis(null);
    }

    private void SetHypothesis(InvestigationHypothesisData hypothesis)
    {
        if (SelectedHypothesis == hypothesis)
            return;
        SelectedHypothesis = hypothesis;
        HypothesisRevision++;
        LastArrangementResult = new ArrangementResult(ArrangementStatus.NotConfigured, 0, 0);
        OnHypothesisChanged?.Invoke();
    }

    public List<InvestigationPictureData> GetAvailablePictures()
    {
        var pictures = new List<InvestigationPictureData>();
        if (SelectedHypothesis == null || SelectedHypothesis.Pictures == null)
            return pictures;

        foreach (InvestigationPictureData picture in m_KnownPictures)
            if (picture != null && SelectedHypothesis.Pictures.Contains(picture))
                pictures.Add(picture);
        return pictures;
    }

    public ArrangementResult CheckArrangement(IReadOnlyList<SlotState> slots)
    {
        bool wasCorrect = LastArrangementResult.IsCorrect;
        ArrangementResult result;
        if (m_Hypotheses.Count > 0 && SelectedHypothesis == null)
            result = new ArrangementResult(ArrangementStatus.NoHypothesisSelected, 0, 0);
        else if (SelectedHypothesis != null)
            result = EvaluateSelectedHypothesis(slots);
        else
            result = EvaluateArrangement(m_PlacementRules, slots);
        LastArrangementResult = result;
        OnArrangementChecked?.Invoke(result);
        if (result.IsCorrect && !wasCorrect)
            OnInvestigationSolved?.Invoke();
        return result;
    }

    private ArrangementResult EvaluateSelectedHypothesis(IReadOnlyList<SlotState> slots)
    {
        if (SelectedHypothesis.Pictures == null)
            return new ArrangementResult(ArrangementStatus.InvalidConfiguration, 0, 0);
        return EvaluateHypothesisArrangement(SelectedHypothesis.Pictures, GetAvailablePictures(), slots);
    }

    // Checks a plain-data snapshot, including ownership and hypothesis membership.
    public static ArrangementResult EvaluateHypothesisArrangement(
        IReadOnlyList<InvestigationPictureData> hypothesisPictures, IReadOnlyList<InvestigationPictureData> availablePictures,
        IReadOnlyList<SlotState> slots)
    {
        if (hypothesisPictures == null)
            return new ArrangementResult(ArrangementStatus.InvalidConfiguration, 0, 0);
        int pictureCount = hypothesisPictures.Count;
        if (pictureCount == 0)
            return new ArrangementResult(ArrangementStatus.NotConfigured, 0, 0);
        var invalid = new ArrangementResult(ArrangementStatus.InvalidConfiguration, 0, pictureCount);
        if (availablePictures == null || slots == null)
            return invalid;

        var definedPictures = new HashSet<InvestigationPictureData>();
        foreach (InvestigationPictureData picture in hypothesisPictures)
            if (picture == null || !definedPictures.Add(picture))
                return invalid;

        var availableSet = new HashSet<InvestigationPictureData>();
        foreach (InvestigationPictureData picture in availablePictures)
        {
            if (picture == null || !definedPictures.Contains(picture))
                return invalid;
            availableSet.Add(picture);
        }

        var placedPictures = new HashSet<InvestigationPictureData>();
        foreach (SlotState slot in slots)
            if (slot.IsOccupied && (slot.Picture == null ||
                !availableSet.Contains(slot.Picture) || !placedPictures.Add(slot.Picture)))
                return new ArrangementResult(ArrangementStatus.Incorrect, 0, pictureCount);

        var rules = new List<PlacementRule>(pictureCount);
        for (int i = 0; i < pictureCount; i++)
        {
            rules.Add(new PlacementRule
            {
                SlotId = $"slot_{i + 1}",
                AllowedPictures = new List<InvestigationPictureData> { hypothesisPictures[i] }
            });
        }

        return EvaluateArrangement(rules, slots);
    }

    // Pure evaluation: can also be used by a different UI or a different puzzle layout.
    public static ArrangementResult EvaluateArrangement(IReadOnlyList<PlacementRule> rules, IReadOnlyList<SlotState> slots)
    {
        if (rules == null || rules.Count == 0)
            return new ArrangementResult(ArrangementStatus.NotConfigured, 0, 0);

        var invalid = new ArrangementResult(ArrangementStatus.InvalidConfiguration, 0, rules.Count);
        if (slots == null)
            return invalid;

        var requiredSlots = new HashSet<string>(StringComparer.Ordinal);
        foreach (PlacementRule rule in rules)
            if (rule == null || string.IsNullOrWhiteSpace(rule.SlotId) || !requiredSlots.Add(rule.SlotId))
                return invalid;

        var slotLookup = new Dictionary<string, SlotState>(StringComparer.Ordinal);
        foreach (SlotState slot in slots)
        {
            if (!requiredSlots.Contains(slot.SlotId))
                continue;
            if (slotLookup.ContainsKey(slot.SlotId))
                return invalid;
            slotLookup.Add(slot.SlotId, slot);
        }

        int correct = 0;
        bool incomplete = false;
        foreach (PlacementRule rule in rules)
        {
            if (!slotLookup.TryGetValue(rule.SlotId, out SlotState slot))
                return invalid;

            switch (rule.Requirement)
            {
                case SlotRequirement.AllowedPictures:
                    if (rule.AllowedPictures == null || rule.AllowedPictures.Count == 0 ||
                        rule.AllowedPictures.Exists(picture => picture == null))
                        return invalid;
                    if (!slot.IsOccupied)
                        incomplete = true;
                    else if (slot.Picture != null && rule.AllowedPictures.Contains(slot.Picture))
                        correct++;
                    break;
                case SlotRequirement.AnyPicture:
                    if (slot.IsOccupied)
                        correct++;
                    else
                        incomplete = true;
                    break;
                case SlotRequirement.Empty:
                    if (!slot.IsOccupied)
                        correct++;
                    break;
                default:
                    return invalid;
            }
        }

        ArrangementStatus status = correct == rules.Count ? ArrangementStatus.Correct :
            incomplete ? ArrangementStatus.Incomplete : ArrangementStatus.Incorrect;
        return new ArrangementResult(status, correct, rules.Count);
    }
}
