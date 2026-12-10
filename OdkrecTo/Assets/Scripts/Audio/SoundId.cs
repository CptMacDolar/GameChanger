// Unity serializes enums as numbers. Preserve existing values when adding sounds.
public enum SoundId
{
    None = 0,
    // UI
    ButtonClick = 100,
    ButtonHover = 101,
    // Gameplay
    NewInteractable = 200,
    Interaction = 201,
    InteractionDoor = 202,
    NewLoopClock = 203,
    //Dialogs
    DialogIntro = 300,
    // Music
    MainTheme = 400
}
