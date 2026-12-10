using UnityEngine;
using UnityEngine.UI;

public class DebugImageDisable : MonoBehaviour
{
    [SerializeField] private Image m_Image;
#if UNITY_EDITOR
    private void OnValidate()
    {
        m_Image = GetComponent<Image>();
    }
#endif

    private void OnEnable()
    {
        if(m_Image != null)
            m_Image.enabled = false;
    }
}
