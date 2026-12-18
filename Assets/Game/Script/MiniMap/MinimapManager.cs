using UnityEngine;
using UnityEngine.UI;

public class MinimapManager : MonoBehaviour
{
    [Header("Minimap References")]
    [SerializeField] private RectTransform _minimapBorder;
    [SerializeField] private RectTransform _mapViewport;
    [SerializeField] private Image _mapImage;
    [SerializeField] private MinimapPlayerTracker _playerTracker;

    [Header("Floor Maps")]
    [SerializeField] private Sprite _floor2Map;
    [SerializeField] private Sprite _floor1Map;
    [SerializeField] private Sprite _basementMap;

    [Header("Floor Layout")]
    [SerializeField] private Vector2 _floorBorderSize;
    [SerializeField] private Vector2 _floorViewportSize;
    [SerializeField] private Vector2 _floorMapSize;

    [Header("Basement Layout")]
    [SerializeField] private Vector2 _basementBorderSize;
    [SerializeField] private Vector2 _basementViewportSize;
    [SerializeField] private Vector2 _basementMapSize;

    [Header("Game Start Position")]
    [SerializeField] private Vector2 _initialIconPosition;

    [Header("Floor 2 Entry Position")]
    [SerializeField] private Vector2 _floor2IconPosition;

    [Header("Floor 1 Entry Positions")]
    [SerializeField] private Vector2 _floor1FromFloor2Position;
    [SerializeField] private Vector2 _floor1FromBasementPosition;

    [Header("Basement Entry Position")]
    [SerializeField] private Vector2 _basementEntryPosition;

    [Header("Movement Scale")]
    [SerializeField] private Vector2 _floor2MovementScale;
    [SerializeField] private Vector2 _floor1MovementScale;
    [SerializeField] private Vector2 _basementMovementScale;

    private void Start()
    {
        SetFloorMap(_floor2Map);
        ResetPlayerIcon(_initialIconPosition, _floor2MovementScale);
    }

    public void ShowFloor2()
    {
        SetFloorMap(_floor2Map);
        ResetPlayerIcon(_floor2IconPosition, _floor2MovementScale);
    }

    public void ShowFloor1FromFloor2()
    {
        SetFloorMap(_floor1Map);
        ResetPlayerIcon(_floor1FromFloor2Position, _floor1MovementScale);
    }

    public void ShowFloor1FromBasement()
    {
        SetFloorMap(_floor1Map);
        ResetPlayerIcon(_floor1FromBasementPosition, _floor1MovementScale);
    }

    public void ShowBasement()
    {
        _mapImage.sprite = _basementMap;
        _minimapBorder.sizeDelta = _basementBorderSize;
        _mapViewport.sizeDelta = _basementViewportSize;
        _mapImage.rectTransform.sizeDelta = _basementMapSize;
        _mapImage.rectTransform.anchoredPosition = Vector2.zero;

        ResetPlayerIcon(_basementEntryPosition, _basementMovementScale);
    }

    private void SetFloorMap(Sprite map)
    {
        _mapImage.sprite = map;
        _minimapBorder.sizeDelta = _floorBorderSize;
        _mapViewport.sizeDelta = _floorViewportSize;
        _mapImage.rectTransform.sizeDelta = _floorMapSize;
        _mapImage.rectTransform.anchoredPosition = Vector2.zero;
    }

    private void ResetPlayerIcon(Vector2 position, Vector2 scale)
    {
        if (_playerTracker == null)
        return;

        if (!_playerTracker.ShowPlayerIcon)
        return;
        
        _playerTracker.ResetTracking(position, scale);
    }
}