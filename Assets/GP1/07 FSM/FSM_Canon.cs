using UnityEngine;
using System;
using System.Collections;

public class FSM_Canon : MonoBehaviour
{
    public enum state
    {
        aiming,
        charging,
        wating
    }
    public state CurrentState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    #region aiming
    // Update is called once per frame
    void Update()
    {
        switch (CurrentState)
        {
            case state.aiming:
                break;
            case state.charging:
                break;
            case state.wating:
                break;
        }
        
        

    }
    void Charging()
    {
        throw new NotImplementedException();
    }
    bool StartCharging()
    {
       if(Input.GetKeyDown(KeyCode.Space))
        {
            return true;
        }
        return false;
    }
    #endregion 
}
