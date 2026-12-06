using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class PictureSlot : MonoBehaviour
{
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

    public bool TryOccupy(DraggablePicture picture)
    {
        if (picture == null || !isActiveAndEnabled || !IsAvailable)
            return false;

        m_Picture = picture;
        return true;
    }

    public void Release(DraggablePicture picture)
    {
        if (m_Picture == picture)
            m_Picture = null;
    }
}
