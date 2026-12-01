using UnityEngine;
using UnityEngine.Events;

public abstract class GameEventBase : MonoBehaviour
{
    [SerializeField]
    private string _id;
    [SerializeField]
    private bool _isOneTime;

    public UnityEvent OnEventTrigger;
    public UnityEvent OnEventFinished;

    public string ID => _id;

    public void Start() 
    {
        //register event
        GameEventManager.Instance.Register(this);
    }
    public virtual void Trigger()
    {
        OnEventTrigger?.Invoke();
    }


    public virtual void Finish()
    {
        OnEventFinished?.Invoke();
        if (_isOneTime == true)
        {
            //unregister event
            GameEventManager.Instance.Unregister(this);
            Destroy(gameObject);
        }
    }
}
