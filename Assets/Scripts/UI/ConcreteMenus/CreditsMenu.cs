using UnityEngine;
using UnityEngine.UI;

public class CreditsMenu : BaseMenu
{
    public override void Initialize(MenuController context)
    {
        base.Initialize(context);
        menuState = MenuState.CreditsMenu;

        if (allButtons.Length == 0)
        {
            Debug.LogWarning($"No buttons found in {name}. Please ensure that buttons are assigned in the inspector.");
            return;
        }

        foreach (Button button in allButtons)
        {
            if (button == null) continue;
            switch (button.name)
            {
                case "Back":
                    button.onClick.AddListener(JumpBack);
                    break;
                case "Settings":
                    button.onClick.AddListener(() => JumpTo(MenuState.SettingsMenu));
                    break;
                default:
                    Debug.LogWarning($"Unrecognized button name {button.name} in {name}. Please ensure that buttons are named correctly.");
                    break;
            }
        }
    }
}
