using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField]
    private Color _normalcolor = Color.white;

    [SerializeField]
    private Color _highloghtColor = Color.white;

    [SerializeField]
    private Image _crosshairImage;

    private void Awake() 
    {
        SetHighlight(false);
    }

    public void SetHighlight(bool value)
    {
        if (value == true)
        {
           _crosshairImage.color = _highloghtColor; 
        }
        else
        {
            _crosshairImage.color = _normalcolor; 
        }
    }
}
