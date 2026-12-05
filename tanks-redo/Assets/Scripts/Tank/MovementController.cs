using UnityEngine;

public abstract class MovementController : MonoBehaviour
{
	public abstract void SetTank(TankController tank);
	public abstract void UpdateMovement();
}
