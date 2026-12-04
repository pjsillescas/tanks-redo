using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MovementController
{
    private bool isInputEnabled;
    // Start is called before the first frame update
    void Start()
    {
        isInputEnabled = true;
    }

    public void DisableInput()
    {
        isInputEnabled = false;
    }

    public void EnableInput()
    {
        isInputEnabled = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void UpdateMovement(TankController tank)
    {
        float horizontal = (isInputEnabled) ? Input.GetAxis("Horizontal") : 0f;
        float vertical = (isInputEnabled) ? Input.GetAxis("Vertical") : 0f;
        bool shoot = (isInputEnabled) ? Input.GetButtonDown("Shoot") : false;
        bool shootSpecial = (isInputEnabled) ? Input.GetButtonDown("ShootSpecial") : false;
        tank.UpdateInputs(horizontal, vertical, shoot, shootSpecial);
    }

}
