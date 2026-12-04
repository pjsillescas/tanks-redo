using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIController : MovementController
{
    public float DetectionRadius = 7;
    public float Dumping = 1;

	public override void UpdateMovement(TankController tank)
	{
        RaycastHit2D[] collisions = Physics2D.CircleCastAll(tank.gameObject.transform.position, DetectionRadius, Vector2.zero);

        float horizontal = 0;
        float vertical = 0;
        bool shoot = false;
        bool shootSpecial = false;
        foreach (RaycastHit2D collision in collisions)
        {
            
            if (collision.collider.gameObject.tag == "Player")
            {
                //Debug.Log("Detectado");

                Vector2 axis = -tank.transform.right;
                Vector2 displacement = collision.collider.gameObject.transform.position - tank.transform.position;
                float cos = Vector2.Dot(displacement.normalized, axis);
                horizontal = cos * Dumping;
                vertical =  Mathf.Sqrt(1 - cos * cos) * Dumping;
                //vertical = -Mathf.Sin(Mathf.Acos(cos)) * Dumping;
                Debug.Log(collision.collider.gameObject.transform.position + " -- " + tank.transform.position + " -- " + displacement + " => " + horizontal + "," + vertical + " [" + cos + "]" + axis);
            }
        }
        
        tank.UpdateInputs(horizontal, vertical, shoot, shootSpecial);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
