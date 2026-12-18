using UnityEngine;
using UnityEngine.UI;

public class MinimapPlayerTracker : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _playerCamera;

    [Header("Movement Settings")]
    [SerializeField] private Vector2 _movementScale = new Vector2(10f, 10f);

    [Header("Rotation Settings")]
    [SerializeField] private float _rotationOffset = -90f;

    [Header("Icon Settings")]
    [SerializeField] private bool _showPlayerIcon = true;

    private RectTransform _iconRect;
    private Image _iconImage;

    private Vector3 _worldStartPosition;
    private Vector2 _iconStartPosition;

    public bool ShowPlayerIcon => _showPlayerIcon;

    private void Awake()
    {
        _iconRect = GetComponent<RectTransform>();
        _iconImage = GetComponent<Image>();

        if (_iconImage != null)
            _iconImage.enabled = _showPlayerIcon;
    }

    private void LateUpdate()
    {
        if (!_showPlayerIcon)
            return;

        if (_player == null || _playerCamera == null)
            return;

        UpdateIconPosition();
        UpdateIconRotation();
    }

    public void ResetTracking(Vector2 startPosition, Vector2 movementScale)
    {
        if (!_showPlayerIcon || _player == null)
            return;

        _movementScale = movementScale;
        _worldStartPosition = _player.position;
        _iconStartPosition = startPosition;

        _iconRect.anchoredPosition = startPosition;
    }

    private void UpdateIconPosition()
    {
        Vector3 playerDelta = _player.position - _worldStartPosition;

        Vector2 mapDelta = new Vector2(
            -playerDelta.x * _movementScale.x,
            -playerDelta.z * _movementScale.y
        );

        _iconRect.anchoredPosition = _iconStartPosition + mapDelta;
    }

    private void UpdateIconRotation()
    {
        float cameraYaw = _playerCamera.eulerAngles.y;

        _iconRect.localEulerAngles = new Vector3(
            0f, 0f, -cameraYaw + _rotationOffset
        );
    }
}