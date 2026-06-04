using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UXF;

public class LogItemPickedUp : MonoBehaviour
{
    public Session session;

    // These store the status of the items
    private bool bananaPicked = false;
    private bool bananaPlaced = false;

    private bool applePicked = false;
    private bool applePlaced = false;

    // when we pick up the item...
    void OnTriggerEnter(Collider other)
    {
        // set the name
        string itemName = other.gameObject.name;

        // logs it
        Debug.Log("Picked up: " + itemName);

        // set status for items
        if (itemName == "Banana")
            bananaPicked = true;

        if (itemName == "Apple")
            applePicked = true;

        // log to csv
        session.CurrentTrial.result["last_event"] = "Pickup_" + itemName;
    }

    // when item is put down...
    void OnTriggerExit(Collider other)
    {
        string itemName = other.gameObject.name;

        Debug.Log("Put down: " + itemName);

        if (itemName == "Banana")
            bananaPlaced = true;

        if (itemName == "Apple")
            applePlaced = true;

        session.CurrentTrial.result["last_event"] = "PutDown_" + itemName;

        // check if both items have been picked up and put down
        CheckTrialEnd();
    }

    void CheckTrialEnd()
    {
        if (bananaPicked && bananaPlaced && applePicked && applePlaced)
        {
            Debug.Log("Trial complete!");

            session.CurrentTrial.result["banana_complete"] = true;
            session.CurrentTrial.result["apple_complete"] = true;

            session.EndCurrentTrial();
        }
    }
}