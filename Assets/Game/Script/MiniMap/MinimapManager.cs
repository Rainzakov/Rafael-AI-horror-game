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
    [SerializeField] private Vector2 _floorMovementScale;
    [SerializeField] private Vector2 _basementMovementScale;

    private enum Floor
    {
        Floor2,
        Floor1,
        Basement
    }

    private enum Floor1Entrance
    {
        FromFloor2,
        FromBasement
    }

    private Floor _currentFloor;
    private Floor1Entrance _activeFloor1Entrance;

    private Vector2 _floor2SavedPosition;
    private Vector2 _floor1FromFloor2SavedPosition;
    private Vector2 _floor1FromBasementSavedPosition;
    private Vector2 _basementSavedPosition;

    private bool _floor1FromFloor2Visited;
    private bool _floor1FromBasementVisited;
    private bool _basementVisited;

    private void Start()
    {
        _currentFloor = Floor.Floor2;

        _floor2SavedPosition = _initialIconPosition;

        SetFloorMap(_floor2Map);
        ResetPlayerIcon(_initialIconPosition, _floorMovementScale);
    }

    public void ShowFloor2()
    {
        SaveCurrentFloorPosition();

        SetFloorMap(_floor2Map);
        _currentFloor = Floor.Floor2;

        ResetPlayerIcon(_floor2SavedPosition, _floorMovementScale);
    }

    public void ShowFloor1FromFloor2()
    {
        SaveCurrentFloorPosition();

        SetFloorMap(_floor1Map);
        _currentFloor = Floor.Floor1;
        _activeFloor1Entrance = Floor1Entrance.FromFloor2;

        Vector2 position = _floor1FromFloor2Visited
            ? _floor1FromFloor2SavedPosition
            : _floor1FromFloor2Position;

        _floor1FromFloor2Visited = true;

        ResetPlayerIcon(position, _floorMovementScale);
    }

    public void ShowFloor1FromBasement()
    {
        SaveCurrentFloorPosition();

        SetFloorMap(_floor1Map);
        _currentFloor = Floor.Floor1;
        _activeFloor1Entrance = Floor1Entrance.FromBasement;

        Vector2 position = _floor1FromBasementVisited
            ? _floor1FromBasementSavedPosition
            : _floor1FromBasementPosition;

        _floor1FromBasementVisited = true;

        ResetPlayerIcon(position, _floorMovementScale);
    }

    public void ShowBasement()
    {
        SaveCurrentFloorPosition();

        _mapImage.sprite = _basementMap;
        _minimapBorder.sizeDelta = _basementBorderSize;
        _mapViewport.sizeDelta = _basementViewportSize;
        _mapImage.rectTransform.sizeDelta = _basementMapSize;
        _mapImage.rectTransform.anchoredPosition = Vector2.zero;

        _currentFloor = Floor.Basement;

        Vector2 position = _basementVisited
            ? _basementSavedPosition
            : _basementEntryPosition;

        _basementVisited = true;

        ResetPlayerIcon(position, _basementMovementScale);
    }

    private void SaveCurrentFloorPosition()
    {
        if (_playerTracker == null)
            return;

        Vector2 currentPosition = _playerTracker.GetIconPosition();

        switch (_currentFloor)
        {
            case Floor.Floor2:
                _floor2SavedPosition = currentPosition;
                break;

            case Floor.Floor1:
                if (_activeFloor1Entrance == Floor1Entrance.FromFloor2)
                {
                    _floor1FromFloor2SavedPosition = currentPosition;
                }
                else
                {
                    _floor1FromBasementSavedPosition = currentPosition;
                }
                break;

            case Floor.Basement:
                _basementSavedPosition = currentPosition;
                break;
        }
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
        if (_playerTracker != null)
        {
            _playerTracker.ResetTracking(position, scale);
        }
    }
}
