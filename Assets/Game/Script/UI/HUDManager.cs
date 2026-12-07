using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [SerializeField]
    private StaminaUI _staminaUI;

    [SerializeField]
    private BatteraLevelUI _batteryLevelUI;

    [SerializeField]
    private InterectionInfoUI _interectionInfoUI;
    [SerializeField]
    private CrosshairUI _crosshairUI;

    private static HUDManager _instance;
    public static HUDManager instance => _instance;
    public StaminaUI StaminaUI => _staminaUI;

    public BatteraLevelUI BatteraLevelUI => _batteryLevelUI;

    public InterectionInfoUI InterectionInfoUI => _interectionInfoUI;

    public CrosshairUI CrosshairUI => _crosshairUI;

    private void Awake() 
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }
}
