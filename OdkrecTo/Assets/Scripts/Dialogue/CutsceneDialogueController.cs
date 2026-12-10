using System;
using TMPro;
using UnityEngine;

public class CutsceneDialogueController : MonoBehaviour
{
    [SerializeField] private CutsceneData cutsceneData;
    [SerializeField] private TMP_Text characterText;
    [SerializeField] private TMP_Text dialogueText;

    private int nextDialogueIndex;
    private SimpleTween fade;

    private void OnEnable()
    {
        nextDialogueIndex = 0;
        if (characterText && dialogueText)
        {
            SetTextAlpha(0f);
            ClearText();
        }
    }

    private void OnDisable()
    {
        fade?.Kill();
        fade = null;
    }

    public void CloseCutscene()
    {
        GameManager.Instance.CountdownTimer.StartTimer();
        gameObject.SetActive(false);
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
