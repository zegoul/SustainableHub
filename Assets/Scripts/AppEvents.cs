using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppEvents : MonoBehaviour
{
    public static AppEvents Instance;

    private void Awake()
    {
        Instance = this;
    }

    public event Action onPointChange;
    public void PointChange()
    {
        if (onPointChange != null)
        {
            onPointChange();
        }
    }
}
