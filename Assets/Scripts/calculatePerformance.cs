using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.XR;
using Image = UnityEngine.UI.Image;

public class calculatePerformance : MonoBehaviour
{
    private string subjectID;
    private bool collectPerformance = false; // initialize as false
    private StreamWriter writePerformance;
    private List<string> shoppingList;
    public GameObject[] grabbableObjects;
    // 6.10.26 2AFC logic
    private List<string> selectableObjects;
    public readLists loader;

    // Initializing some more variables here
    private List<string> pickedThisTrial;
    private List<string> collectedThisTrial;
    private int incorrectPicks = 0;
    private int correctPicks = 0;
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
    private Vector3 peasPosition;
    private Vector3 pumpkinPosition;
    private Vector3 cakePosition;
    private Vector3 icecreamPosition;
    private Vector3 candyPosition;
    private Vector3 lollipopPosition;
    private Vector3 cerealPosition;
    private Vector3 eggsPosition;
    private Vector3 crackersPosition;
    private Vector3 pretzelPosition;

    // for freezing Y position
    private float playerPositionY;



    // 5.29.26 for 2AFC logic
    public GameObject[] pairA;
    public GameObject[] pairB;
    public GameObject[] pairC;
    public GameObject[] pairD;
    public GameObject[] pairE;
    public GameObject[] pairF;
    public GameObject[] pairG;
    public GameObject[] pairH;


    // 7.31.26 trying to make list items show as images
    public Image Image1;
    public Image Image2;
    public Image Image3;
    public Image Image4;
    public Image Image5;
    public Image Image6;
    public Image Image7;
    public Image Image8;

    // 8.18.26 star logic
    public Image star1;
    public Image star2;
    public Image star3;
    public Image star4;
    public Image star5;
    public Image star6;
    public Image star7;
    public Image star8;
    public Image star9;

    public Sprite starSprite;
    public Sprite transparentSprite;

    public Sprite appleSprite;
    public Sprite cherrySprite;
    public Sprite berrySprite;
    public Sprite bananaSprite;
    public Sprite cornSprite;
    public Sprite carrotSprite;
    public Sprite peasSprite;
    public Sprite pumpkinSprite;
    public Sprite icecreamSprite;
    public Sprite cakeSprite;
    public Sprite lollipopSprite;
    public Sprite candySprite;
    public Sprite cerealSprite;
    public Sprite pretzelSprite;
    public Sprite eggsSprite;
    public Sprite crackersSprite;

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
        peasPosition = GameObject.Find("Peas").transform.position;
        pumpkinPosition = GameObject.Find("Pumpkin").transform.position;
        cakePosition = GameObject.Find("Cake").transform.position;
        icecreamPosition = GameObject.Find("Icecream").transform.position;
        candyPosition = GameObject.Find("Candy").transform.position;
        lollipopPosition = GameObject.Find("Lollipop").transform.position;
        crackersPosition = GameObject.Find("Crackers").transform.position;
        cerealPosition = GameObject.Find("Cereal").transform.position;
        eggsPosition = GameObject.Find("Eggs").transform.position;
        pretzelPosition = GameObject.Find("Pretzel").transform.position;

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
        pickedThisTrial = new List<string>();
        // Begin with trial 1
        trialNumber = 1;

        // start with 1 star
        star1.sprite = starSprite;

        // 6.10.26 2AFC logic
        selectableObjects = new List<string>();

        foreach (GameObject obj in grabbableObjects)
        {
            selectableObjects.Add(obj.name);
        }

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
        // 6.24.26 attempting to clean csv
        //old string header = "EpochTime,UTCTime,Trial,ObjectName,Result, Duration";
        string header = "EpochTime,UTCTime,Trial,Event,ObjectName,Result,Duration";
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

        makeGray();
        makeWhite();

        // 8.21.26 keep stars from being negative
        noNegativeStars();

        // 8.14.26 gray out list
        grayOutList();

        // 6.21.26 2AFC "gray out"
        if (collectedThisTrial.Count == 0 && pickedThisTrial.Count == 0)
        {
            foreach (GameObject obj in grabbableObjects)

            {
                var objRenderer = obj.GetComponent<Renderer>();
                objRenderer.material.SetColor("_BaseColor", Color.white);

            }
        }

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

        // 6.10.26 2AFC logic
        // FIRST if selectableObjects.Contains(cleanName) then do the following:
        if (selectableObjects.Contains(cleanName)) {
            if (shoppingList.Contains(cleanName) && !collectedThisTrial.Contains(cleanName))
            {
                result = "Correct";
                // play correctSound at the player's position at full volume
                AudioSource.PlayClipAtPoint(correctSound, Camera.main.transform.position, 1.0f);

                // Add to collected set
                collectedThisTrial.Add(cleanName);
                correctPicks++;
                // update list so that it strikes-through
                UpdateListDisplay();
                // 6.10.26 2AFC logic
                selectableObjects.Remove(cleanName); //and it has to remove its pair
                addStar();


            }
            else
            {
                // 7.22.26 testing snapping item back to shelf if its wrong
                if (cleanName == "Apple") { GameObject.Find("Apple").transform.position = applePosition; }
                result = "Incorrect";
                AudioSource.PlayClipAtPoint(incorrectSound, Camera.main.transform.position, 1.0f);
                // 6.10.26 2AFC logic
                pickedThisTrial.Add(cleanName);
                selectableObjects.Remove(cleanName); //and it has to remove its pair
                // 8.20.26 working!
                addIncorrect();
            }

            // else (if selectableObjects does NOT contain cleanName) then record the item grabbed as below, but otherwise do not do anything
        } else {
            result = "pickedUnselectable";
        }

        //6.13.26 2AFC logic
        // if object in pair is the object grabbed, make it and its pair unselectable
        foreach (GameObject objp in pairA)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairA)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairB)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairB)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairC)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairC)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairD)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairD)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairE)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairE)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairF)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairF)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairG)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairG)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        foreach (GameObject objp in pairH)
        {
            if (objp.name == cleanName)
            {
                foreach (GameObject pairObj in pairH)
                {
                    selectableObjects.Remove(pairObj.name);
                }
            }
        }

        // Below is writing the time an item was grabbed, the trial number, the item, and correct/incorrect
        string dataLine = ((int)(Time.time * 1000)).ToString();
        dataLine += "," + DateTime.UtcNow.ToString("o");
        // 6.24.26 attempting to clean script
        // old dataLine += "," + trialNumber;
        dataLine += "," + trialNumber;
        dataLine += "," + "pickup";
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

        // make items gray
        foreach (GameObject obj in grabbableObjects)
        {
            var objRenderer = obj.GetComponent<Renderer>();
            objRenderer.material.SetColor("_BaseColor", Color.gray);
        }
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

        // make items gray
        foreach (GameObject obj in grabbableObjects)
        {
            var objRenderer = obj.GetComponent<Renderer>();
            objRenderer.material.SetColor("_BaseColor", Color.gray);
        }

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
        // 7.14.26 fixing list/select bug
        foreach (GameObject obj in grabbableObjects)
        {
            obj.SetActive(false);
        }

        triggerPressStartTime = Time.time;

        if (leftHandModel != null)
            leftHandModel.SetActive(false);

        if (listObject != null)
            listObject.SetActive(true);
    }

    void OnTriggerReleased()
    {

        // 7.14.26 fixing list/select bug
        foreach (GameObject obj in grabbableObjects)
        {
            obj.SetActive(true);
        }
        float duration = Time.time - triggerPressStartTime;

        // 6.10.26 2AFC logic
        selectableObjects = new List<string>();

        foreach (GameObject obj in grabbableObjects)
        {
            selectableObjects.Add(obj.name);
        }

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
        // 6.24.26 attempt to clean script
        // old dataLine += ",ListViewed," + duration;
        dataLine += ",ListViewed," + "," + "," + duration;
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
        pickedThisTrial.Clear();
        incorrectPicks = 0;
        correctPicks = 0;

        UpdateListDisplay();
        // 5.22 edit: call function to reset item locations
        RestockShelves();

        // start with 1 star
        star1.sprite = starSprite;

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

        // make items white
        makeWhite();

        // make images white
        resetList();

        // 8.18.26 star logic
        restartStar();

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

        // 8.1.26 make list image appears
        listImages();
    }


    void listImages()
    {
        if (shoppingList.Contains("Eggs")) { Image8.sprite = eggsSprite; } else { Image8.sprite = crackersSprite; }
        if (shoppingList.Contains("Apple")) { Image1.sprite = appleSprite; } else { Image1.sprite = cherrySprite; }
        if (shoppingList.Contains("Berry")) { Image2.sprite = berrySprite; } else { Image2.sprite = bananaSprite; }
        if (shoppingList.Contains("Corn")) { Image3.sprite = cornSprite; } else { Image3.sprite = carrotSprite; }
        if (shoppingList.Contains("Peas")) { Image4.sprite = peasSprite; } else { Image4.sprite = pumpkinSprite; }
        if (shoppingList.Contains("Icecream")) { Image5.sprite = icecreamSprite; } else { Image5.sprite = cakeSprite; }
        if (shoppingList.Contains("Lollipop")) { Image6.sprite = lollipopSprite; } else { Image6.sprite = candySprite; }
        if (shoppingList.Contains("Cereal")) { Image7.sprite = cerealSprite; } else { Image7.sprite = pretzelSprite; }
        // if (item == "Apple") { Image1.sprite = appleSprite; } else { Image1.sprite = cherrySprite;  }
        // if (item == "Berry") { Image2.sprite = berrySprite; } else { Image2.sprite = bananaSprite; }
        // if (item == "Corn") { Image3.sprite = cornSprite; } else { Image3.sprite = carrotSprite; }
        //if (item == "Peas") { Image4.sprite = peasSprite; } else { Image4.sprite = pumpkinSprite; }
        //if (item == "Icecream") { Image5.sprite = icecreamSprite; } else { Image5.sprite = cakeSprite; }
        //if (item == "Lollipop") { Image6.sprite = lollipopSprite; } else { Image6.sprite = candySprite; }
        //if (item == "Cereal") { Image7.sprite = cerealSprite; } else { Image7.sprite = pretzelSprite; }
        //if (item == "Eggs") { Image8.sprite = eggsSprite; } else { Image8.sprite = crackersSprite; }


    }

    // 8.14.26 gray out list images
    void grayOutList()
    {
        if (collectedThisTrial.Count > 0) { 
        if (collectedThisTrial.Contains("Eggs")) { Image8.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Crackers")) { Image8.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Apple")) { Image1.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Cherry")) { Image1.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Berry")) { Image2.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Banana")) { Image2.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Corn")) { Image3.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Carrot")) { Image3.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Peas")) { Image4.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Pumpkin")) { Image4.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Icecream")) { Image5.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Cake")) { Image5.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Lollipop")) { Image6.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Candy")) { Image6.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Cereal")) { Image7.color = new Color32(169, 169, 169, 255); }
        if (collectedThisTrial.Contains("Pretzel")) { Image7.color = new Color32(169, 169, 169, 255); }
    }
    } 

    void resetList()
    {
        Image1.color = new Color32(255, 255, 255, 255);
        Image2.color = new Color32(255, 255, 255, 255);
        Image3.color = new Color32(255, 255, 255, 255);
        Image4.color = new Color32(255, 255, 255, 255);
        Image5.color = new Color32(255, 255, 255, 255);
        Image6.color = new Color32(255, 255, 255, 255);
        Image7.color = new Color32(255, 255, 255, 255);
        Image8.color = new Color32(255, 255, 255, 255);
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
        GameObject.Find("Peas").transform.position = peasPosition;
        GameObject.Find("Pumpkin").transform.position = pumpkinPosition;
        GameObject.Find("Cake").transform.position = cakePosition;
        GameObject.Find("Icecream").transform.position = icecreamPosition;
        GameObject.Find("Candy").transform.position = candyPosition;
        GameObject.Find("Lollipop").transform.position = lollipopPosition;
        GameObject.Find("Cereal").transform.position = cerealPosition;
        GameObject.Find("Crackers").transform.position = crackersPosition;
        GameObject.Find("Pretzel").transform.position = pretzelPosition;
        GameObject.Find("Eggs").transform.position = eggsPosition;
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

    void makeGray()
    // 6.27.26 if startNewTrial screen is inactive:
    // 7.10.26 removing collectedThisTrial.Count != 0
    {
        if (newTrialUI.activeInHierarchy == false && endExpUI.activeInHierarchy == false)
        {
            foreach (GameObject obj in grabbableObjects)
                if (!selectableObjects.Contains(obj.name))
                {
                    var objRenderer = obj.GetComponent<Renderer>();
                    objRenderer.material.SetColor("_BaseColor", Color.gray);
                }
        }
    }


    void makeWhite()
    {
        if (newTrialUI.activeInHierarchy == false && endExpUI.activeInHierarchy == false) { 
            foreach (GameObject obj in grabbableObjects)
                if (selectableObjects.Contains(obj.name))
                {
                    var objRenderer = obj.GetComponent<Renderer>();
                    objRenderer.material.SetColor("_BaseColor", Color.white);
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
        pairC[UnityEngine.Random.Range(0, pairC.Length)].name,
        pairD[UnityEngine.Random.Range(0, pairD.Length)].name,
        pairE[UnityEngine.Random.Range(0, pairE.Length)].name,
        pairF[UnityEngine.Random.Range(0, pairF.Length)].name,
        pairG[UnityEngine.Random.Range(0, pairG.Length)].name,
        pairH[UnityEngine.Random.Range(0, pairH.Length)].name
    };
    }

    // 8.18.26 star logic
    void addStar()
    {
        if (correctPicks - incorrectPicks == 1) { star2.sprite = starSprite; star3.sprite = transparentSprite; star4.sprite = transparentSprite; star5.sprite = transparentSprite; star6.sprite = transparentSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 2) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = transparentSprite; star5.sprite = transparentSprite; star6.sprite = transparentSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 3) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = transparentSprite; star6.sprite = transparentSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 4) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = starSprite; star6.sprite = transparentSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 5) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = starSprite; star6.sprite = starSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 6) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = starSprite; star6.sprite = starSprite; star7.sprite = starSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 7) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = starSprite; star6.sprite = starSprite; star7.sprite = starSprite; star8.sprite = starSprite; star9.sprite = transparentSprite; }
        if (correctPicks - incorrectPicks == 8) { star2.sprite = starSprite; star3.sprite = starSprite; star4.sprite = starSprite; star5.sprite = starSprite; star6.sprite = starSprite; star7.sprite = starSprite; star8.sprite = starSprite; star9.sprite = starSprite; }
        //if (star2.sprite == transparentSprite) { star2.sprite = starSprite; } else if (star3.sprite == transparentSprite) { star3.sprite = starSprite; } else if (star4.sprite == transparentSprite) { star4.sprite = starSprite; } else if (star5.sprite == transparentSprite) { star5.sprite = starSprite; } else if (star6.sprite == transparentSprite) { star6.sprite = starSprite; } else if (star7.sprite == transparentSprite) { star7.sprite = starSprite; } else if (star8.sprite == transparentSprite) { star8.sprite = starSprite; } else if (star9.sprite == transparentSprite) { star9.sprite = starSprite; }

    }

    void restartStar()
    {
        if (collectedThisTrial.Count == 0) { star2.sprite = transparentSprite; star3.sprite = transparentSprite; star4.sprite = transparentSprite; star5.sprite = transparentSprite; star6.sprite = transparentSprite; star7.sprite = transparentSprite; star8.sprite = transparentSprite; star9.sprite = transparentSprite; }
    }


    void addIncorrect()
    {
        incorrectPicks++;
        if (star9.sprite == starSprite) { star9.sprite = transparentSprite; } else if (star8.sprite == starSprite) { star8.sprite = transparentSprite; } else if (star7.sprite == starSprite) { star7.sprite = transparentSprite; } else if (star6.sprite == starSprite) { star6.sprite = transparentSprite; } else if (star5.sprite == starSprite) { star5.sprite = transparentSprite; } else if (star4.sprite == starSprite) { star4.sprite = transparentSprite; } else if (star3.sprite == starSprite) { star3.sprite = transparentSprite; } else if (star2.sprite == starSprite) { star2.sprite = transparentSprite; } else if (star1.sprite == starSprite) { star1.sprite = transparentSprite; }
    }

    // below should not let correct - incorrect get below zero 
    void noNegativeStars()
    {
        if (correctPicks - incorrectPicks < 0) { correctPicks = incorrectPicks; }
    }

    void OnApplicationQuit()
{
    if (writePerformance != null)
    {
        writePerformance.Close();
    }
 }
}
