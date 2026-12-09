using UnityEngine;
using UnityEngine.UI;

public class HelperButtonPlayCutscene : MonoBehaviour
{
    public Button button;
    public int CineIndex;

    void Start()
    {
        button.onClick.AddListener(Helper_PlayCine);
    }

    void Helper_PlayCine()
    {
        GameManager.Instance.gameObject.GetComponent<CinematicController>().PlayCinematicFromIndex(CineIndex);
        button.gameObject.SetActive(false);
    }
}
