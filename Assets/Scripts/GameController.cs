using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    [HideInInspector] public InputSystem_Actions input;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        else
        {
            Instance = this;
        }

        input = new InputSystem_Actions();
        input.UI.Enable();
        input.Player.Enable();
    }
}
