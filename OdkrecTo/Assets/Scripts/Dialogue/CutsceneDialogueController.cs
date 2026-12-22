using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneDialogueController : MonoBehaviour
{
    [SerializeField] private CutsceneData cutsceneData;
    [SerializeField] private TMP_Text characterText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(0f)] private float closeFadeDuration = 0.75f;

    private int nextDialogueIndex;
    private CanvasGroup cutsceneGroup;
    private SimpleTween fade;
    private SimpleTween closeFade;

    private void OnEnable()
    {
        if (!TryGetComponent(out cutsceneGroup))
            cutsceneGroup = gameObject.AddComponent<CanvasGroup>();

        cutsceneGroup.alpha = 1f;
        nextDialogueIndex = 0;
        if (characterText && dialogueText)
        {
            SetTextAlpha(0f);
            ClearText();
        }
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        fade?.Kill();
        fade = null;
        closeFade?.Kill();
        closeFade = null;
        Cursor.visible = true;
    }

    public void CloseCutscene()
    {
        if (!isActiveAndEnabled || closeFade != null)
            return;

        closeFade = cutsceneGroup.TweenFade(this, 0f, closeFadeDuration)
            .SetEase(TweenEase.Linear)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                GameManager.Instance.CountdownTimer.StartTimer();
                gameObject.SetActive(false);
            });
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowNextText()
    {
        if (!CanPlayDialogue() || nextDialogueIndex >= cutsceneData.DialogueLines.Count)
            return;

        DialogueLine line = cutsceneData.DialogueLines[nextDialogueIndex++];
        FadeTo(0f, cutsceneData.FadeOutDuration, () =>
        {
            characterText.text = line.Speaker ?? string.Empty;
            dialogueText.text = line.Line ?? string.Empty;
            if (characterText.text.Length > 0 || dialogueText.text.Length > 0)
                FadeTo(1f, cutsceneData.FadeInDuration);
        });
    }

    public void HideText()
    {
        if (CanPlayDialogue())
            FadeTo(0f, cutsceneData.FadeOutDuration, ClearText);
    }

    private bool CanPlayDialogue()
    {
        return isActiveAndEnabled && cutsceneData && characterText && dialogueText;
    }

    private void ClearText()
    {
        characterText.text = string.Empty;
        dialogueText.text = string.Empty;
    }

    private void SetTextAlpha(float alpha)
    {
        characterText.alpha = alpha;
        dialogueText.alpha = alpha;
    }

    private void FadeTo(float alpha, float duration, Action onComplete = null)
    {
        fade?.Kill();
        fade = null;

        if (duration <= 0f || dialogueText.alpha == alpha)
        {
            SetTextAlpha(alpha);
            onComplete?.Invoke();
            return;
        }

        fade = SimpleTween.Value(this, dialogueText, dialogueText.alpha, alpha, duration, SetTextAlpha)
            .SetEase(TweenEase.Linear)
            .OnComplete(() =>
            {
                fade = null;
                onComplete?.Invoke();
            });
    }
}
