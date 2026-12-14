
using UnityEngine;

public class MinimapPlayerTracker : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _playerCamera;

    [Header("Movement Settings")]
    [SerializeField] private Vector2 _movementScale = new Vector2(10f, 10f);

    [Header("Rotation Settings")]
    [SerializeField] private float _rotationOffset = -90f;

    private RectTransform _iconRect;

    private Vector3 _worldStartPosition;
    private Vector2 _iconStartPosition;

    private void Awake()
    {
        _iconRect = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        if (_player == null || _playerCamera == null)
            return;

        UpdateIconPosition();
        UpdateIconRotation();
    }

    public Vector2 GetIconPosition()
    {
        return _iconRect.anchoredPosition;
    }

    public void ResetTracking(Vector2 startPosition, Vector2 movementScale)
    {
        if (_player == null)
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
            0f,
            0f,
            -cameraYaw + _rotationOffset
        );
    }
}
