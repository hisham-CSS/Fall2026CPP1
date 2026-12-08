using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    public BaseMenu[] allMenus;
    public MenuState initState = MenuState.MainMenu;

    public BaseMenu currentMenu => _currentMenu;
    private BaseMenu _currentMenu;

    private Dictionary<MenuState, BaseMenu> menuDictionary = new Dictionary<MenuState, BaseMenu>();
    private Stack<MenuState> menuHistory = new Stack<MenuState>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (allMenus.Length == 0)
        {
            allMenus = GetComponentsInChildren<BaseMenu>(true);
        }

        foreach (BaseMenu menu in allMenus)
        {
            if (menu == null) continue;

            menu.Initialize(this);

            if (!menuDictionary.ContainsKey(menu.menuState))
            {
                menuDictionary.Add(menu.menuState, menu);
            }
            else
            {
                Debug.LogWarning($"Duplicate menu state {menu.menuState} found in {menu.name}. Ignoring this menu.");
            }
        }

        //jump to initial state
        JumpTo(initState);
    }

    public void JumpTo(MenuState newMenu, bool isBackNav = false)
    {
        if (!menuDictionary.ContainsKey(newMenu))
        {
            Debug.LogWarning($"Menu state {newMenu} not found in menu dictionary.");
            return;
        }
        if (_currentMenu == menuDictionary[newMenu])
        {
            Debug.LogWarning($"Already in menu state {newMenu}. Ignoring jump.");
            return;
        }

        if (_currentMenu != null)
        {
            _currentMenu.Exit();
        }

        _currentMenu = menuDictionary[newMenu];
        _currentMenu.Enter();

        if (!isBackNav)
        {
            if(menuHistory.Count > 0 && menuHistory.Contains(newMenu))
            {
                List<MenuState> tempList = new List<MenuState>();
                while (menuHistory.Peek() != newMenu)
                {
                    tempList.Add(menuHistory.Pop());
                }

                menuHistory.Pop(); // Remove the target menu from the history

                // Push the target menu back onto the stack
                for (int i = tempList.Count - 1; i >= 0; i--)
                {
                    menuHistory.Push(tempList[i]);
                }
            }
            menuHistory.Push(newMenu);
        }
    }

    public void JumpBack()
    {
        if (menuHistory.Count > 0)
        {
            // Pop the current menu
            menuHistory.Pop();
            // Get the previous menu
            JumpTo(menuHistory.Peek(), true);
        }
        else
        {
            Debug.LogWarning("No previous menu to jump back to.");
        }
    }

}
