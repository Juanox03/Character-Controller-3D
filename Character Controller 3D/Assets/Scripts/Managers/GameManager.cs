using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    public void ToggleMouse(bool value)
    {
        Cursor.visible = value;

        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
    }
}