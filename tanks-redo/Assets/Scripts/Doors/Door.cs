using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public enum Status { Closed, Open };

    public Status DoorStatus; // Current status
    public Sprite ClosedSprite; // Doorframe sprite to show when it's closed
    public Sprite OpenSprite; // Doorframe sprite to show when it's open
    public SpriteRenderer Extreme1; // Doorframe on one side
    public SpriteRenderer Extreme2; // Doorframe on the other side
    public GameObject Door1; // Actual door first part
    public GameObject Door2; // Actual door second part

    // Start is called before the first frame update
    void Start()
    {
        SetStatus(Status.Closed);
    }

    public void SetStatus(Status status)
    {
        this.DoorStatus = status;
        bool isClosed = status == Status.Closed;
        
        // Open/close door
        Door1.SetActive(isClosed);
        Door2.SetActive(isClosed);

        // Set corresponding sprites in the doorframe
        Extreme1.sprite = (isClosed) ? ClosedSprite : OpenSprite;
        Extreme2.sprite = (isClosed) ? ClosedSprite : OpenSprite;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
