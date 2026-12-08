using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : BaseMenu
{
    public override void Initialize(MenuController context)
    {
        base.Initialize(context);
        menuState = MenuState.MainMenu;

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
                case "Start":
                    button.onClick.AddListener(() => SceneManager.LoadScene("Game"));
                    break;
                case "Settings":
                    button.onClick.AddListener(() => JumpTo(MenuState.SettingsMenu));
                    break;
                case "Credits":
                    button.onClick.AddListener(() => JumpTo(MenuState.CreditsMenu));
                    break;
                case "Quit":
                    button.onClick.AddListener(QuitGame);
                    break;
                default:
                    Debug.LogWarning($"Unrecognized button name {button.name} in {name}. Please ensure that buttons are named correctly.");
                    break;
            }
        }

    }
}
