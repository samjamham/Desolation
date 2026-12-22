using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonInteraction_UI : FirstPersonInteraction
{
    [SerializeField] protected FirstPersonInteractableUI m_UserInterface;
    [SerializeField] protected GameObject m_Player;

    protected virtual void DisplayUI()
    {
        m_UserInterface.DisplayUI();
        m_Player.GetComponent<PlayerInput>().enabled = false;
        Time.timeScale = 0.0f;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }
}
