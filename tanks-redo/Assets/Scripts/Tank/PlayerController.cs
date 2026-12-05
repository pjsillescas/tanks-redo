using UnityEngine;

public class PlayerController : MovementController
{
    InputActions inputActions;
	TankController tank;

	private void Awake()
	{
		tank = null;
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

	public override void SetTank(TankController tank)
	{
		this.tank = tank;
	}

    public override void UpdateMovement()
    {
		if (tank == null)
		{
			return;
		}

        var moveVector = inputActions.Player.Move.ReadValue<Vector2>();
        var horizontal = moveVector.x;
        var vertical = moveVector.y;
        var shoot = inputActions.Player.Shoot.WasPressedThisFrame();
		var specialAttack = inputActions.Player.SpecialAttack.WasPressedThisFrame();
		tank.UpdateInputs(horizontal, vertical, shoot, specialAttack);
	}

	private void Update()
	{
		UpdateMovement();
	}
}
