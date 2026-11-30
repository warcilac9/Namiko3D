using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public InputHandler inputHandler;
    public PauseManager pauseManager;
    public InputHandlerBtn inputHandlerBtn;

    public Stack<Canvas> menus = new Stack<Canvas>();
    public Canvas[] canvasInScene;

    void OnEnable()
    {
        inputHandler.pauseGame += ActivateMenu;
        inputHandler.unPauseGame += ActivateMenu;
        inputHandlerBtn.openMenu += ChangeMenu;
        inputHandlerBtn.resumeGame += ActivateMenu;
    }

    void OnDisable()
    {
        inputHandler.pauseGame -= ActivateMenu;
        inputHandler.unPauseGame -= ActivateMenu;
        inputHandlerBtn.openMenu -= ChangeMenu;
        inputHandlerBtn.resumeGame -= ActivateMenu;
    }

    void Start()
    {
        menus.Push(canvasInScene[0]);
    }

    public void Update()
    {
        Debug.Log("Num menus: " + menus.Count);
    }

    public void ChangeMenu(int canvasToEnable)
    {
        if (canvasToEnable < 0 || canvasToEnable >= canvasInScene.Length)
        {
            Debug.LogError(
                $"Menu index {canvasToEnable} is outside the configured canvas list.",
                this
            );
            return;
        }

        Canvas nextMenu = canvasInScene[canvasToEnable];
        if (nextMenu == null)
        {
            Debug.LogError($"No canvas is configured for menu index {canvasToEnable}.", this);
            return;
        }

        if (menus.Count == 0 || menus.Peek() != nextMenu)
        {
            if (menus.Count > 0)
            {
                menus.Peek().enabled = false;
            }

            menus.Push(nextMenu);
        }

        for (int indexPanels = 0; indexPanels < canvasInScene.Length; indexPanels++)
        {
            if (canvasInScene[indexPanels] != null)
            {
                canvasInScene[indexPanels].enabled = canvasInScene[indexPanels] == nextMenu;
            }
        }
    }

    public void ActivateMenu()
    {
        //Debug.Log(menus.Count + " menu count");
        if (pauseManager.isPaused == false)
        {
            pauseManager.GamePaused();
            canvasInScene[0].enabled = true;
        }
        else
        {
            if (menus.Count > 1)
            {
                menus.Pop().enabled = false;
                menus.Peek().enabled = true;
                return;
            }
            if (menus.Count == 1 && pauseManager.isPaused)
            {
                pauseManager.GamePaused();
                canvasInScene[0].enabled = false;
            }
        }
    }
}
