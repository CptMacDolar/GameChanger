using UnityEngine;
using UnityEngine.UI;

public class NewLoopButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Button Button;
    void Start()
    {
        Button.onClick.AddListener(() => GameManager.Instance.OutOfTimeController.NewLoop());
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
