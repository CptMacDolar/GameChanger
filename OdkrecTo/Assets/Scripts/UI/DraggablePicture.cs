using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class DraggablePicture : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField, Tooltip("Legacy string ID. Placement rules use the Picture Data asset reference instead.")]
    private string m_PictureId;
    [SerializeField] private InvestigationPictureData m_PictureData;

    [SerializeField, Tooltip("Movement bounds. If empty, uses this picture's parent.")]
    private RectTransform m_Board;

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
        if (m_Board == null)
            m_Board = transform.parent as RectTransform;
        ApplyPictureImage();
    }

    private void Start()
    {
        ClampToBoard();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (m_IsDragging || eventData.button != PointerEventData.InputButton.Left || m_Board == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                m_Board, eventData.position, eventData.pressEventCamera, out Vector2 pointer))
            return;

        ReleaseSlot();
        m_IsDragging = true;
        m_PointerId = eventData.pointerId;
        m_PointerOffset = m_Board.InverseTransformPoint(m_RectTransform.position) - (Vector3)pointer;
        transform.SetAsLastSibling();
        transform.TweenScale(this, Vector3.one * 1, 0.25f);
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
            if (distance < closestDistance && CanFitAt(slot.Center))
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
            transform.TweenScale(this, Vector3.one * 1.5f, 0.25f);
        }
    }

    private void LateUpdate()
    {
        if (m_CurrentSlot != null)
        {
            if (!m_CurrentSlot.isActiveAndEnabled || !CanFitAt(m_CurrentSlot.Center))
                ReleaseSlot();
            else
                MoveCenterTo(m_CurrentSlot.Center);
        }

        // Also respects bounds after a Canvas resize or a change to the board size.
        ClampToBoard();
    }

    private void OnDisable()
    {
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

    private void GetBoundsOnBoard(out Vector2 min, out Vector2 max)
    {
        m_RectTransform.GetWorldCorners(m_Corners);
        min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        foreach (Vector3 corner in m_Corners)
        {
            Vector2 point = m_Board.InverseTransformPoint(corner);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }
    }

    private bool CanFitAt(Vector3 worldCenter)
    {
        GetBoundsOnBoard(out Vector2 min, out Vector2 max);
        Vector3 currentCenter = m_RectTransform.TransformPoint(m_RectTransform.rect.center);
        Vector2 offset = m_Board.InverseTransformVector(worldCenter - currentCenter);
        Rect bounds = m_Board.rect;
        const float tolerance = 0.01f;
        return min.x + offset.x >= bounds.xMin - tolerance && max.x + offset.x <= bounds.xMax + tolerance &&
               min.y + offset.y >= bounds.yMin - tolerance && max.y + offset.y <= bounds.yMax + tolerance;
    }

    private void ClampToBoard()
    {
        if (m_Board == null || m_RectTransform == null)
            return;

        GetBoundsOnBoard(out Vector2 min, out Vector2 max);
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
