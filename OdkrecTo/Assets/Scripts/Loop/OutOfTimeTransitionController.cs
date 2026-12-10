using UnityEngine;
using System.Collections;

public class OutOfTimeTransitionController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] public SoundId SoundId;
    [SerializeField] private GameObject Cutscene;
    [SerializeField] private GameObject Background;
    [SerializeField] private Vector3 NewLocation;

    [SerializeField] private float WaitDuration = 4f;

    private Coroutine animationCoroutine;

    private void OnEnable()
    {
        GameManager.Instance.CountdownTimer.OnTimerEnded += HandleTimerEnded;
        Cutscene.SetActive(false);
        Background.SetActive(false);
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.CountdownTimer.OnTimerEnded -= HandleTimerEnded;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private void HandleTimerEnded()
    {
        if (animationCoroutine != null)
            return;

        GameManager.Instance.AudioManager.Play(SoundId);

        Cutscene.SetActive(true);
        Background.SetActive(true);

        animationCoroutine = StartCoroutine(PlayAnimation());
    }

    private IEnumerator PlayAnimation()
    {
        animator.Play("ClockAnimation", 0, 0f);

        yield return new WaitForSeconds(WaitDuration);

        animationCoroutine = null;

        Cutscene.SetActive(false);
        Background.SetActive(false);

        GameManager.Instance.UIManager.MapUI.TeleportPlayerToRoom(0);
        GameManager.Instance.CountdownTimer.StartTimer();
    }
}