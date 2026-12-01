using System;
using UnityEngine;

public class DropObjectEvent : GameEventBase
{
    [SerializeField]
    private Rigidbody _dropObjectPhysics;

    public override void Trigger()
    {
        _dropObjectPhysics.useGravity = true;
        base.Trigger();
    }
}
