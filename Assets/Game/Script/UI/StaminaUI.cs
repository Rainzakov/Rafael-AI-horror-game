using UnityEngine.UI;
using UnityEngine;

public class StaminaUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;

    [SerializeField]
    private Image _staminafill;

    public void SetVisible(bool value)
    {
        _uiObject?.SetActive(value);
    }

    public void SetStaminaFill(float value, float macValue)
    {
        if (_staminafill != null)
        {
            _staminafill.fillAmount = value / macValue;
        }
    }
}
