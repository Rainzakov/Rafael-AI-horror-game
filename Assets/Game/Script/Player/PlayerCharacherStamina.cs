using System.Collections;
using System.Xml.Serialization;
using UnityEngine;

public class PlayerCharacherStamina : MonoBehaviour
{

    [SerializeField]
    private PlayerCharacterMovement _charatherMovement;

    [SerializeField]
    private float _maxStamina = 100;

    [SerializeField]
    private float _sprintStaminaCost = 20;

    [SerializeField]
    private float _staminaRegenValue = 20;

    [SerializeField]
    private AudioSource _breathingAudio;

    private float _currentStamina;
    private Coroutine _stopRegenStaminaCorutine;

    private bool _isWaitingRegenStamina;


    void Start()
    {
        _currentStamina = _maxStamina;
        HUDManager.instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);   
    }

    private void Update()
    {
        CalculateStamina();
    }

    public void CalculateStamina()
    {
        if (_charatherMovement.Enabled == false)
        {
            return;
        }
        if (_charatherMovement.IsSprint)
        {
            if (_stopRegenStaminaCorutine != null)
            {
                StopCoroutine(_stopRegenStaminaCorutine);
                _stopRegenStaminaCorutine = null;
            }
            _isWaitingRegenStamina = false;
            // kurangi stamina
            if (_currentStamina > 0)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                _charatherMovement.SetSprint(false);
            }
        }
        else 
        {
            // Regen stamina
            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
            }
            else if(_isWaitingRegenStamina == false)
            {
                _stopRegenStaminaCorutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
        }
        _currentStamina = Mathf.Clamp( _currentStamina,0, _maxStamina );
        _breathingAudio.volume = Mathf.Clamp01((1 - (_currentStamina / _maxStamina)) * 2f);
        HUDManager.instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }

    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);
        HUDManager.instance.StaminaUI.SetVisible(false);

    }

}
