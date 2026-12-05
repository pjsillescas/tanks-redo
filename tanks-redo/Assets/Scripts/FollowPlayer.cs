using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
	[SerializeField]
	private string playerTag = "Player";
	private Transform player;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		var playerObject = GameObject.FindGameObjectWithTag(playerTag);
		player = (playerObject != null) ? playerObject.transform : null;
	}

	// Update is called once per frame
	void Update()
	{
		if (player != null)
		{
			var pos = player.position;
			transform.position = new Vector3(pos.x, pos.y, transform.position.z);
		}
	}
}
