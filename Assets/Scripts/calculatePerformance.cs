using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class calculatePerformance : MonoBehaviour
{
    private string subjectID;
    private bool collectPerformance = false; // initialize as false
    private StreamWriter writePerformance;
    private List<string> shoppingList;
    public GameObject[] grabbableObjects;
    public readLists loader;

    // Initializing some more variables here
    private List<string> collectedThisTrial;
    private int trialNumber;
    public GameObject newTrialUI;
    public GameObject endExpUI;
    public AudioClip correctSound;
    public AudioClip incorrectSound;
    public TextMeshPro listText;

    // for making the list appear
    private InputDevice leftHandDevice;
    private bool isTriggerPressed = false;
    private float triggerPressStartTime;
    public GameObject leftHandModel;
    public GameObject listObject;

    // for resetting items
    private Vector3 applePosition;
    private Vector3 berryPosition;
    private Vector3 bananaPosition;
    private Vector3 cherryPosition;
    private Vector3 cornPosition;
    private Vector3 carrotPosition;

    // for freezing Y position
    private float playerPositionY;
   


    // 5.29.26 for 2AFC logic
    public GameObject[] pairA;
    public GameObject[] pairB;
    public GameObject[] pairC;

    // Below creates a dictionary which will allow us to collect data on events and what objects were involved
    private Dictionary<GameObject, string> objectEventDict = new Dictionary<GameObject, string>();

    void Awake()
    {
        // for resetting item position
        applePosition = GameObject.Find("Apple").transform.position;
        berryPosition = GameObject.Find("Berry").transform.position;
        bananaPosition = GameObject.Find("Banana").transform.position;
        cherryPosition = GameObject.Find("Cherry").transform.position;
        cornPosition = GameObject.Find("Corn").transform.position;
        carrotPosition = GameObject.Find("Carrot").transform.position;

        // 6.3.26 attempt to freeze up/down position
        playerPositionY = GameObject.Find("Player").transform.position.y;

        // 6.1.26 2AFC logic
        MakeNewList();
    }
    void Start()
    {
        // below is to check for bug
        Debug.Log("Instance ID: " + GetInstanceID());
        // Load the shopping list
        // 6.1.26 2AFC logic
        //shoppingList = loader.allShoppingLists[0];
        // Make sure the list shows the correct list of items
        UpdateListDisplay();
        // Below logs in the console the path where data is stored
        Debug.Log(Application.persistentDataPath);
        // Participant Id is a unique string
        subjectID = Guid.NewGuid().ToString();
        // Initialize list that stores what items were picked up
        collectedThisTrial = new List<string>();
        // Begin with trial 1
        trialNumber = 1;

        // Below begins process for making the list appear
        // First initialize the input device that will trigger the list
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        // the leftHandDevice is the first device in the list
        if (devices.Count > 0)
        {
            leftHandDevice = devices[0];
        }

        // Create a new CSV file with the participant ID as the name
        // (Application.persistentDataPath is the folder for the data)
        //(true at the end means we are appending data - not overwriting it)
        writePerformance = new StreamWriter(Application.persistentDataPath + "/" + subjectID + ".csv", true);
        writePerformance.AutoFlush = true;

        // below is to check for bug
        Debug.Log("Writer initialized: " + (writePerformance != null));

        // Below begins process for storing what item was collected
        // For each grabbed object...
        foreach (GameObject obj in grabbableObjects)
        {
            // grab variable is whether or not something grabbable is being grabbed
            var grab = obj.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            // If something was in fact grabbed...
            if (grab != null)
            {
                // ... run the OnObjectGrabbed function
                grab.selectEntered.AddListener((interactor) =>
                {
                    OnObjectGrabbed(obj);
                });
            }
        }


        // Write the column names to the CSV file
        string header = "EpochTime,UTCTime,Trial,ObjectName,Result, Duration";
        writePerformance.WriteLine(header);

// Start the data collection immediately when the scene starts
collectPerformance = true;
}
    // Continue the process for making the list appear
    // Update checks if instructions are true or false at every frame
    void Update()
    {
        // below is to check for bug
        //Debug.Log("Writer still alive? " + (writePerformance != null));
        //EnsureWriterInitialized();

        // 6.3.26 attempt to freeze up/down position
        FreezePlayerYPosition();

        // Check if items fell
        ifItemsFell();

        // Below makes sure the leftHandDevice is still in-the-world (isn't deactivated)
        if (!leftHandDevice.isValid)
        {
            // This just asks Unity what device is active for the left hand
            var devices = new List<InputDevice>();
            InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
            // And whatever it finds, makes it the left hand
            if (devices.Count > 0)
            {
                leftHandDevice = devices[0];
            }
            return;
        }

        // Below will listen if trigger is pressed, if so, run OnTriggerPressed, & vice versa
        bool triggerValue;
        if (leftHandDevice.TryGetFeatureValue(CommonUsages.triggerButton, out triggerValue))
        {
            if (triggerValue && !isTriggerPressed)
            {
                OnTriggerPressed();
            }

            if (!triggerValue && isTriggerPressed)
            {
                OnTriggerReleased();
            }

            isTriggerPressed = triggerValue;
        }
    }

    // Below is the function that logs whether the item is correct + plays sound
    void OnObjectGrabbed(GameObject obj)
    {
        string cleanName = obj.name.Replace("(Clone)", "");
        string result;

        if (shoppingList.Contains(cleanName))
        {
            result = "Correct";
            // play correctSound at the player's position at full volume
            AudioSource.PlayClipAtPoint(correctSound, Camera.main.transform.position, 1.0f);

            // Add to collected set
            collectedThisTrial.Add(cleanName);
            // update list so that it strikes-through
            UpdateListDisplay();

        }
        else
        {
            result = "Incorrect";
            AudioSource.PlayClipAtPoint(incorrectSound, Camera.main.transform.position, 1.0f);
        }

        // Below is writing the time an item was grabbed, the trial number, the item, and correct/incorrect
        string dataLine = ((int)(Time.time * 1000)).ToString();
        dataLine += "," + DateTime.UtcNow.ToString("o");
        dataLine += "," + trialNumber;
        dataLine += "," + cleanName + "," + result;
        // Below added as a safeguard against crash...
        if (writePerformance != null)
        {
            writePerformance.WriteLine(dataLine);
        }

        // Check if trial is complete
        CheckTrialComplete();
    }

void CheckTrialComplete()
    {
        // Are ALL shopping list items collected?
        bool allCollected = true;

        foreach (string item in shoppingList)
        {
            if (!collectedThisTrial.Contains(item))
            {
                allCollected = false;
                break;
            }
        }

        if (allCollected)
        {
            EndTrial();
        }

    }
    void EndTrial()
    {
        Debug.Log("Trial complete!");

        // Show trial-complete UI
        if (newTrialUI != null)
        {
            newTrialUI.SetActive(true);
        }
        // end experiment after 4th trial 
        if (trialNumber == 4)
        {
           EndExp();
        }
    }

    void EndExp()
    {
        Debug.Log("Experiment complete!");

        // Show end-experiment UI
        if (endExpUI != null)
        {
            endExpUI.SetActive(true);
            newTrialUI.SetActive(false);
        }
    }

    // Below deactivates the hand and activates the list when the trigger is pressed
    // It also logs the time that the treigger was pressed and released
    void OnTriggerPressed()
    {
        triggerPressStartTime = Time.time;

        if (leftHandModel != null)
            leftHandModel.SetActive(false);

        if (listObject != null)
            listObject.SetActive(true);
    }

    void OnTriggerReleased()
    {
        float duration = Time.time - triggerPressStartTime;

        // below is to check for bug
        Debug.Log("Instance ID: " + GetInstanceID());

        if (leftHandModel != null)
            leftHandModel.SetActive(true);

        if (listObject != null)
            listObject.SetActive(false);

        // Log duration the trigger was pressed in for
        string dataLine = ((int)(Time.time * 1000)).ToString();
        dataLine += "," + DateTime.UtcNow.ToString("o");
        dataLine += "," + trialNumber;
        dataLine += ",ListViewed," + duration;
        // below is to try to fix NullReferenceException error
        if (writePerformance != null)
        {
            writePerformance.WriteLine(dataLine);
        }
        else
        {
            Debug.LogError("writePerformance is NULL");
        }
    }
    public void StartNewTrial()
    {
        // Increment trial by 1
        trialNumber++;

        // 5.29.26 drafting 2AFC logic
        MakeNewList();

        // Reset collected items
        collectedThisTrial.Clear();

        UpdateListDisplay();
        // 5.22 edit: call function to reset item locations
         RestockShelves();

        // Hide trial-complete UI
        if (newTrialUI != null)
        {
            newTrialUI.SetActive(false);
        }

        // Hide end-experiment UI
        if (endExpUI != null)
        {
            endExpUI.SetActive(false);
        }

        Debug.Log("Starting trial " + trialNumber);
    }
    // Below writes the shopping list onto the list object
    void UpdateListDisplay()
    {
        // Below was for debugging
        //Debug.Log("loader: " + loader);
        //Debug.Log("shoppingList is null? " + (shoppingList == null));
        //Debug.Log("collectedThisTrial is null? " + (collectedThisTrial == null));
        //Debug.Log("listText: " + listText);

        if (listText == null) return;

        if (shoppingList == null)
        {
            Debug.LogError("shoppingList is NULL — cannot display list");
            return;
        }

        if (collectedThisTrial == null)
        {
            Debug.LogError("collectedThisTrial is NULL — initializing it now");
            collectedThisTrial = new List<string>();
        }

        string display = "";

        foreach (string item in shoppingList)
        {
            if (collectedThisTrial.Contains(item))
            {
                display += "<s>- " + item + "</s>\n";
            }
            else
            {
                display += "- " + item + "\n";
            }
        }

        listText.text = display;
    }

    // 5.22 edit: reset item location function
    void RestockShelves()
    {
    GameObject.Find("Apple").transform.position = applePosition;
    GameObject.Find("Berry").transform.position = berryPosition;
    GameObject.Find("Banana").transform.position = bananaPosition;
    GameObject.Find("Cherry").transform.position = cherryPosition;
    GameObject.Find("Corn").transform.position = cornPosition;
    GameObject.Find("Carrot").transform.position = carrotPosition;
    }
    // Below was a function for debugging
    void EnsureWriterInitialized()
    {
        if (writePerformance == null)
        {
            Debug.LogWarning("Reinitializing writePerformance...");

            if (string.IsNullOrEmpty(subjectID))
                subjectID = Guid.NewGuid().ToString();

            writePerformance = new StreamWriter(
                Application.persistentDataPath + "/" + subjectID + ".csv", true
            );

            writePerformance.AutoFlush = true;
        }
    }

    void ifItemsFell()
    {
        
        // below for checking if items fell
        foreach (GameObject obj in grabbableObjects)
        {
            //Debug.Log("grabbaleObjects position" + obj.transform.position.y);
            if (obj.transform.localPosition.y < 0)
              {
            RestockShelves();
         }
         }
    }

    // 6.3.26 attempt to freeze up/down position
    void FreezePlayerYPosition()
    {
        Transform player = GameObject.Find("Player").transform;

        Vector3 pos = player.position;
        pos.y = playerPositionY;
        player.position = pos;
    }

    // 5.29.26 drafting 2AFC logic
    void MakeNewList()
    {
        shoppingList = new List<string>()
    {
        pairA[UnityEngine.Random.Range(0, pairA.Length)].name,
        pairB[UnityEngine.Random.Range(0, pairB.Length)].name,
        pairC[UnityEngine.Random.Range(0, pairC.Length)].name
    };
    }

    void OnApplicationQuit()
{
    if (writePerformance != null)
    {
        writePerformance.Close();
    }
 }
}
