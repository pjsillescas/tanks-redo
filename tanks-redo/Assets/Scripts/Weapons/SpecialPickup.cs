using UnityEngine;

public class SpecialPickup : MonoBehaviour
{
	public int NumSpecials = 1; // Number of items this pickup will add
	
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Player")
		{
			TankController tankController = collision.gameObject.GetComponent<TankController>();
			if (tankController.CanAddSpecial())
			{
				tankController.AddSpecial(this.NumSpecials);
				Destroy(this.gameObject);
			}
		}
	}
}
