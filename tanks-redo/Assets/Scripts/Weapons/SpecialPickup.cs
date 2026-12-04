using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialPickup : MonoBehaviour
{
    public int NumSpecials = 1; // Number of items this pickup will add

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

	private void OnTriggerEnter2D(Collider2D collision)
	{
        if (collision.gameObject.tag == "Player")
        {
            TankController tankController = collision.gameObject.GetComponent<TankController>();
            tankController.AddSpecial(this.NumSpecials);
            Destroy(this.gameObject);
        }
    }
}
