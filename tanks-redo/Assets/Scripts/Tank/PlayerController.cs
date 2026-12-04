using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerController : MovementController
{
    InputActions inputActions;

    private bool isInputEnabled;

	private void Awake()
	{
        inputActions = new InputActions();
	}

	private void OnEnable()
	{
        inputActions.Enable();
	}

	private void OnDisable()
	{
		inputActions.Disable();
	}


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
        /*
        float horizontal = (isInputEnabled) ? Input.GetAxis("Horizontal") : 0f;
        float vertical = (isInputEnabled) ? Input.GetAxis("Vertical") : 0f;
        bool shoot = (isInputEnabled) ? Input.GetButtonDown("Shoot") : false;
        bool shootSpecial = (isInputEnabled) ? Input.GetButtonDown("ShootSpecial") : false;
        tank.UpdateInputs(horizontal, vertical, shoot, shootSpecial);
        */

        var moveVector = inputActions.Player.Move.ReadValue<Vector2>();
        var horizontal = moveVector.x;
        var vertical = moveVector.y;
        var shoot = inputActions.Player.Shoot.WasPressedThisFrame();
		var specialAttack = inputActions.Player.SpecialAttack.WasPressedThisFrame();
		tank.UpdateInputs(horizontal, vertical, shoot, specialAttack);
	}

}
