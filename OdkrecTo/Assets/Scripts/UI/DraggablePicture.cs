using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class DraggablePicture : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private InvestigationPictureData m_PictureData;

    [SerializeField, Tooltip("Movement bounds. If empty, uses this picture's parent.")]
    private RectTransform m_Board;

    [SerializeField] private CanvasGroup m_Tooltip;
    [SerializeField] private TextMeshProUGUI m_TooltipText;

    [Header("Hover")]
    [SerializeField, Min(1f)] private float m_HoverScale = 1.05f;
    [SerializeField, Min(0f)] private float m_HoverDuration = 0.14f;

    private const float TooltipDelay = 0.5f;
    private const float TooltipFadeDuration = 0.15f;
    private const float TooltipGap = 12f;
    private const float CanvasPadding = 12f;

    private RectTransform m_TooltipRect;
    private RectTransform m_TooltipCanvasRect;
    private float m_TooltipMaxWidth;
    private float m_TooltipPreferredWidth;
    private float m_TooltipPreferredHeight;
    private Coroutine m_TooltipDelayRoutine;
    private SimpleTween m_TooltipFade;
    private int? m_HoverPointerId;
    private Vector3 m_RestScale;
    private SimpleTween m_ScaleTween;

    private RectTransform m_RectTransform;
    private PictureSlot m_CurrentSlot;
    private readonly Vector3[] m_Corners = new Vector3[4];
    private Vector3 m_PointerOffset;
    private bool m_IsDragging;
    private int m_PointerId;

    public RectTransform Board => m_Board;
    public InvestigationPictureData PictureData => m_PictureData;

    public void Initialize(InvestigationPictureData picture, RectTransform board)
    {
        HideTooltip();
        ReleaseSlot();
        m_PictureData = picture;
        m_Board = board;
        ApplyPictureImage();
        ClampToBoard();
    }

    private void ApplyPictureImage()
    {
        if (m_PictureData == null)
            return;
        UnityEngine.UI.Image image = GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.sprite = m_PictureData.Image;
            image.preserveAspect = true;
        }
    }

    private void Awake()
    {
        m_RectTransform = GetComponent<RectTransform>();
        m_RestScale = m_RectTransform.localScale;
        if (m_Tooltip != null)
        {
            m_TooltipRect = (RectTransform)m_Tooltip.transform;
            m_TooltipMaxWidth = m_TooltipRect.sizeDelta.x;
            m_Tooltip.gameObject.SetActive(false);
        }

        if (m_Board == null)
            m_Board = transform.parent as RectTransform;
        ApplyPictureImage();
    }

    private void Start()
    {
        ClampToBoard();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!m_IsDragging)
            ShowHover(eventData, m_HoverDuration);
    }

    private void ShowHover(PointerEventData eventData, float scaleDuration)
    {
        m_HoverPointerId = eventData.pointerId;
        Vector3 hoverScale = m_RestScale * m_HoverScale;
        Vector3 center = m_CurrentSlot != null
            ? m_CurrentSlot.Center
            : m_RectTransform.TransformPoint(m_RectTransform.rect.center);
        TweenScale(m_Board == null || CanFitAt(center, hoverScale) ? hoverScale : m_RestScale, scaleDuration);

        if (m_TooltipRect == null || m_TooltipText == null || m_PictureData == null)
            return;

        string text = string.IsNullOrWhiteSpace(m_PictureData.PictureTooltip)
            ? m_PictureData.PictureName
            : m_PictureData.PictureTooltip;
        if (string.IsNullOrWhiteSpace(text))
            return;

        HideTooltip();
        m_TooltipDelayRoutine = StartCoroutine(ShowTooltipAfterDelay(text));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId != m_HoverPointerId)
            return;

        m_HoverPointerId = null;
        HideTooltip();
        if (!m_IsDragging)
            TweenScale(m_RestScale, m_HoverDuration);
    }

    private void TweenScale(Vector3 target, float duration)
    {
        m_ScaleTween?.Kill();
        if (duration <= 0f || transform.localScale == target)
        {
            m_ScaleTween = null;
            transform.localScale = target;
            return;
        }

        m_ScaleTween = transform.TweenScale(this, target, duration).SetUpdate(true);
    }

    private IEnumerator ShowTooltipAfterDelay(string text)
    {
        yield return new WaitForSecondsRealtime(TooltipDelay);
        m_TooltipDelayRoutine = null;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            yield break;

        m_TooltipCanvasRect = (RectTransform)canvas.rootCanvas.transform;
        // Draw above the board and use canvas coordinates independently of the picture's rotation and scale.
        m_TooltipRect.SetParent(m_TooltipCanvasRect, false);
        m_TooltipRect.SetAsLastSibling();
        m_Tooltip.alpha = 0f;
        m_TooltipText.text = text;
        m_Tooltip.gameObject.SetActive(true);
        PositionTooltip(true);
        m_TooltipFade = m_Tooltip.TweenFade(this, 1f, TooltipFadeDuration).SetUpdate(true);
    }

    private void HideTooltip()
    {
        if (m_TooltipDelayRoutine != null)
        {
            StopCoroutine(m_TooltipDelayRoutine);
            m_TooltipDelayRoutine = null;
        }

        m_TooltipFade?.Kill();
        m_TooltipFade = null;
        if (m_TooltipRect == null || m_TooltipCanvasRect == null)
            return;

        m_Tooltip.gameObject.SetActive(false);
        m_TooltipRect.SetParent(m_RectTransform, false);
        m_TooltipCanvasRect = null;
    }

    private void PositionTooltip(bool measureText = false)
    {
        Rect bounds = m_TooltipCanvasRect.rect;
        float padding = Mathf.Min(CanvasPadding, Mathf.Min(bounds.width, bounds.height) * 0.25f);
        RectTransform textRect = m_TooltipText.rectTransform;
        Vector2 textPadding = textRect.offsetMin - textRect.offsetMax;
        if (measureText)
            m_TooltipPreferredWidth = Mathf.Ceil(m_TooltipText.preferredWidth + textPadding.x);

        float width = Mathf.Min(Mathf.Min(m_TooltipPreferredWidth, m_TooltipMaxWidth), bounds.width - 2f * padding);
        float maxHeight = bounds.height - 2f * padding;

        Vector2 size = m_TooltipRect.sizeDelta;
        if (measureText || !Mathf.Approximately(size.x, width))
        {
            float textWidth = Mathf.Max(1f, width - textPadding.x);
            float preferredHeight = m_TooltipText.GetPreferredValues(m_TooltipText.text, textWidth, float.PositiveInfinity).y;
            m_TooltipPreferredHeight = Mathf.Max(1f, Mathf.Ceil(preferredHeight + textPadding.y));
        }

        size = new Vector2(width, Mathf.Min(m_TooltipPreferredHeight, maxHeight));
        if (m_TooltipRect.sizeDelta != size)
            m_TooltipRect.sizeDelta = size;

        GetBoundsIn(m_TooltipCanvasRect, out Vector2 pictureMin, out Vector2 pictureMax);
        float spaceBelow = pictureMin.y - TooltipGap - (bounds.yMin + padding);
        float spaceAbove = bounds.yMax - padding - pictureMax.y - TooltipGap;
        float y = spaceBelow >= size.y || spaceBelow >= spaceAbove
            ? pictureMin.y - TooltipGap - size.y * 0.5f
            : pictureMax.y + TooltipGap + size.y * 0.5f;
        Vector2 halfSize = size * 0.5f;
        float x = (pictureMin.x + pictureMax.x) * 0.5f;
        m_TooltipRect.localPosition = new Vector3(
            Mathf.Clamp(x, bounds.xMin + padding + halfSize.x, bounds.xMax - padding - halfSize.x),
            Mathf.Clamp(y, bounds.yMin + padding + halfSize.y, bounds.yMax - padding - halfSize.y),
            0f);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (m_IsDragging || eventData.button != PointerEventData.InputButton.Left || m_Board == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                m_Board, eventData.position, eventData.pressEventCamera, out Vector2 pointer))
            return;

        HideTooltip();
        m_HoverPointerId = null;
        ReleaseSlot();
        m_IsDragging = true;
        m_PointerId = eventData.pointerId;
        m_PointerOffset = m_Board.InverseTransformPoint(m_RectTransform.position) - (Vector3)pointer;
        transform.SetAsLastSibling();
        m_RestScale = Vector3.one;
        TweenScale(m_RestScale, 0.25f);
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!m_IsDragging || eventData.pointerId != m_PointerId || m_Board == null)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                m_Board, eventData.position, eventData.pressEventCamera, out Vector2 pointer))
        {
            m_RectTransform.position = m_Board.TransformPoint((Vector3)pointer + m_PointerOffset);
            ClampToBoard();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!m_IsDragging || eventData.pointerId != m_PointerId)
            return;

        OnDrag(eventData);
        m_IsDragging = false;
        if (m_Board == null)
            return;

        PictureSlot closestSlot = null;
        float closestDistance = float.PositiveInfinity;
        foreach (PictureSlot slot in m_Board.GetComponentsInChildren<PictureSlot>())
        {
            if (!slot.isActiveAndEnabled || !slot.IsAvailable ||
                !RectTransformUtility.RectangleContainsScreenPoint(
                    slot.RectTransform, eventData.position, eventData.pressEventCamera))
                continue;

            float distance = (slot.Center - m_RectTransform.TransformPoint(m_RectTransform.rect.center)).sqrMagnitude;
            if (distance < closestDistance && CanFitAt(slot.Center, m_RectTransform.localScale))
            {
                closestSlot = slot;
                closestDistance = distance;
            }
        }

        if (closestSlot != null && closestSlot.TryOccupy(this))
        {
            m_CurrentSlot = closestSlot;
            MoveCenterTo(closestSlot.Center);
            transform.rotation = closestSlot.transform.rotation;
            m_RestScale = Vector3.one * 1.5f;
        }

        GameObject hovered = eventData.pointerCurrentRaycast.gameObject;
        if (hovered != null && hovered.transform.IsChildOf(transform))
            ShowHover(eventData, 0.25f);
        else
            TweenScale(m_RestScale, 0.25f);
    }

    private void LateUpdate()
    {
        if (m_CurrentSlot != null)
        {
            if (!m_CurrentSlot.isActiveAndEnabled || !CanFitAt(m_CurrentSlot.Center, m_RectTransform.localScale))
                ReleaseSlot();
            else
                MoveCenterTo(m_CurrentSlot.Center);
        }

        // Also respects bounds after a Canvas resize or a change to the board size.
        ClampToBoard();
        if (m_TooltipCanvasRect != null)
            PositionTooltip();
    }

    private void OnDisable()
    {
        HideTooltip();
        m_HoverPointerId = null;
        m_ScaleTween?.Kill();
        m_ScaleTween = null;
        if (enabled)
            transform.localScale = m_RestScale;
        m_IsDragging = false;
        // Closing the entire board keeps the arrangement. Hiding a photo itself
        // (e.g. on hypothesis change) still frees its slot.
        if (gameObject.activeSelf && m_Board != null && !m_Board.gameObject.activeInHierarchy)
            return;
        ReleaseSlot();
    }

    private void OnDestroy()
    {
        ReleaseSlot();
    }

    private void ReleaseSlot()
    {
        if (m_CurrentSlot != null)
            m_CurrentSlot.Release(this);
        m_CurrentSlot = null;
    }

    private void MoveCenterTo(Vector3 worldCenter)
    {
        m_RectTransform.position += worldCenter - m_RectTransform.TransformPoint(m_RectTransform.rect.center);
    }

    private void GetBoundsIn(RectTransform relativeTo, out Vector2 min, out Vector2 max)
    {
        m_RectTransform.GetWorldCorners(m_Corners);
        min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        foreach (Vector3 corner in m_Corners)
        {
            Vector2 point = relativeTo.InverseTransformPoint(corner);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }
    }

    private bool CanFitAt(Vector3 worldCenter, Vector3 localScale)
    {
        m_RectTransform.GetLocalCorners(m_Corners);
        Vector3 localCenter = m_RectTransform.rect.center;
        Vector3 boardCenter = m_Board.InverseTransformPoint(worldCenter);
        Matrix4x4 pictureToBoard = m_Board.worldToLocalMatrix * m_RectTransform.parent.localToWorldMatrix *
            Matrix4x4.TRS(Vector3.zero, m_RectTransform.localRotation, localScale);
        Rect bounds = m_Board.rect;
        const float tolerance = 0.01f;

        foreach (Vector3 corner in m_Corners)
        {
            Vector3 point = boardCenter + pictureToBoard.MultiplyVector(corner - localCenter);
            if (point.x < bounds.xMin - tolerance || point.x > bounds.xMax + tolerance ||
                point.y < bounds.yMin - tolerance || point.y > bounds.yMax + tolerance)
                return false;
        }

        return true;
    }

    private void ClampToBoard()
    {
        if (m_Board == null || m_RectTransform == null)
            return;

        GetBoundsIn(m_Board, out Vector2 min, out Vector2 max);
        Rect bounds = m_Board.rect;
        Vector3 correction = new Vector3(
            GetCorrection(min.x, max.x, bounds.xMin, bounds.xMax),
            GetCorrection(min.y, max.y, bounds.yMin, bounds.yMax), 0f);
        m_RectTransform.position += m_Board.TransformVector(correction);
    }

    private static float GetCorrection(float min, float max, float boundMin, float boundMax)
    {
        // An oversized picture cannot fit: keep it centered on this axis.
        if (max - min > boundMax - boundMin)
            return (boundMin + boundMax - min - max) * 0.5f;
        if (min < boundMin)
            return boundMin - min;
        if (max > boundMax)
            return boundMax - max;
        return 0f;
    }
}
