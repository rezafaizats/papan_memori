using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface ITouchedUI
{
    public UnityEvent InvokeEvents
    {
        set;
        get;
    }

    public float duration
    {
        set;
        get;
    }

    public bool rayDetected
    {
        set;
        get;
    }

}
