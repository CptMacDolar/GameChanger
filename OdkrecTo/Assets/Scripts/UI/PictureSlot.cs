using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class PictureSlot : MonoBehaviour
{
    [SerializeField, Tooltip("Unique slot ID within this board, e.g. slot_1. Used by investigation rules.")]
    private string m_SlotId;

    private RectTransform m_RectTransform;
    private DraggablePicture m_Picture;

    public RectTransform RectTransform
    {
        get
        {
            if (m_RectTransform == null)
                m_RectTransform = GetComponent<RectTransform>();
            return m_RectTransform;
        }
    }

    public Vector3 Center => RectTransform.TransformPoint(RectTransform.rect.center);
    public bool IsAvailable => m_Picture == null;
    public DraggablePicture Picture => m_Picture;
    public string SlotId => m_SlotId;
    public event Action OnPictureChanged;

    public bool TryOccupy(DraggablePicture picture)
    {
        if (picture == null || !isActiveAndEnabled || !IsAvailable)
            return false;

        m_Picture = picture;
        OnPictureChanged?.Invoke();
        return true;
    }

    public void Release(DraggablePicture picture)
    {
        if (m_Picture == picture)
        {
            m_Picture = null;
            OnPictureChanged?.Invoke();
        }
    }
}
