using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// This script should be attached to one of the hands

// Commented out below because I am not using Tobii
//using Tobii.XR;

/// (Below is OG)
/// <summary>
/// This DataCollector records position of each hidden object (the ones used for building the structure)
/// every 20 milisecond, it collects event of each object (grasped/released), local gaze position (xyz) which is gaze in relation to each object
/// It tracks global eye gaze: origin and xyz coordinates, saccades, and fixation -> this can be used to determine scanpaths if necessary
/// Values for saccades and fixations are taken from here https://developer.tobii.com/xr/learn/eye-behavior/eye-movements/ 
/// </summary>
/// 
// MonoBehaviour just means that this script can interact with the game elements
public class DataCollector : MonoBehaviour
{
    // Below initiates variables
    public GameObject[] hiddenElements;
    public GameObject leftController;
    public GameObject rightController;
    public GameObject pushButton; // to end the game so the data gets saved
    // 'private' means that only this script can access them
    private string participantID;
    // This is whether data colleciton is active; default it to be false until stated otherwise
    private bool isCollecting = false;
    private StreamWriter writer; // This is what writes to the csv
    // Below creates a dictionary which will allow us to collect data on events and what objects were involved
    private Dictionary<GameObject, string> objectEventDict = new Dictionary<GameObject, string>();
    // Below is commented out because it was OG for eyetracking
    //private Vector3 lastGazePosition;
    //private float lastGazeTime;
    //private float saccadeStartTime;
    //private bool isSaccade = false;

    // Start() means it becomes automatically active at the start of the scene
    void Start()
    {
        Debug.Log(Application.persistentDataPath);
        // participant Id is a unique string
        participantID = Guid.NewGuid().ToString();

        // Create a new CSV file with the participant ID as the name
        // (Application.persistentDataPath is the folder for the data)
        //(true at the end means we are appending data - not overwriting it)
        writer = new StreamWriter(Application.persistentDataPath + "/" + participantID + ".csv", true);

        // Write the header line to the CSV file
        string header = "EpochTime,UTCTime,HandUsed";
        // Below will loop through each tracked object
        foreach (GameObject element in hiddenElements)
        {
            // Below writes the position data into columns
            header += "," + element.name + "PosX," + element.name + "PosY," + element.name + "PosZ," + element.name + "Event";
            // Below commented out because it was OG for eyetracking
            //header += "," + element.name + "GazePosX," + element.name + "GazePosY," + element.name + "GazePosZ";
            // Below accesses the grab interactable from tracked objects, listens for when they are released and grasped, and then writes it to the dictionary
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = element.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            objectEventDict[element] = "None";
            grabInteractable.selectExited.AddListener((interactor) => {
                objectEventDict[element] = "Released";
            });
            grabInteractable.selectEntered.AddListener((interactor) => {
                objectEventDict[element] = "Grasped";
            });
        }
        // Below commented out because it was OG for eyetracking
        //header += ",WorldGazeOriginX,WorldGazeOriginY,WorldGazeOriginZ,WorldGazeDirectionX,WorldGazeDirectionY,WorldGazeDirectionZ,FixationPointX,FixationPointY,FixationPointZ,Saccade";
        writer.WriteLine(header);

        // Start the data collection immediately when the scene starts
        isCollecting = true;
        // This must reference CollectData below
        StartCoroutine(CollectData());
    }
    // IEnumerator is a coroutine, meaning it runs over time
    IEnumerator CollectData()
    {
        while (isCollecting)
        {
            //// Record the position of each hidden element every 20 milliseconds
            /// 
            // Below writes the time in milliseconds as a string, (int) means no decimals allowed
            // Time.time means time-since-start-of-scene
            string dataLine = ((int)(Time.time * 1000)).ToString();
            // Below sets the time to UTC ISO 8601 format, adds it to dataLine
            dataLine += "," + DateTime.UtcNow.ToString("o");
            // Below adds to dataLine which controller is being used (like an ifelse statement)
            // Note that it assumes that only one controller is active at a time
            // Also it will always default to Left if both are active whatsoever
            dataLine += "," + (leftController.activeSelf ? "Left" : "Right");
            // Below commented out because it was OG for eyetracking
            //TobiiXR_EyeTrackingData eyeTrackingData = TobiiXR.GetEyeTrackingData(TobiiXR_TrackingSpace.World);
            //Vector3 eyePosition = eyeTrackingData.GazeRay.Origin;
            //Vector3 eyeDirection = eyeTrackingData.GazeRay.Direction;

            // Below loops through every tracked object
            foreach (GameObject element in hiddenElements)
            {
                // Below gets its position (tracked objects)
                Vector3 position = element.transform.position;
                // Below commented out because it was OG for eyetracking
                //Vector3 gazePosition = element.transform.InverseTransformPoint(eyePosition);

                // Below adds it to dataLine
                dataLine += "," + position.x + "," + position.y + "," + position.z + "," + objectEventDict[element];
                //dataLine += "," + gazePosition.x + "," + gazePosition.y + "," + gazePosition.z;
            }
            // Below commented out because it was OG for eyetracking
            //dataLine += "," + eyePosition.x + "," + eyePosition.y + "," + eyePosition.z;
            //dataLine += "," + eyeDirection.x + "," + eyeDirection.y + "," + eyeDirection.z;
            // if (Vector3.Distance(lastGazePosition, eyePosition) < 0.01f && Time.time - lastGazeTime >= 0.05f && Time.time - lastGazeTime <= 0.6f) //// These values are taken from Tobii SKD Eye Movement Recording methodology
            //{
            //    dataLine += "," + eyePosition.x + "," + eyePosition.y + "," + eyePosition.z;
            //    isSaccade = false;
            //}
            //else
            //{
            //    dataLine += ",,,";
            //    if (!isSaccade)
            //    {
            //        saccadeStartTime = Time.time;
            //       isSaccade = true;
            //    }
            //    else if (Time.time - saccadeStartTime >= 0.02f && Time.time - saccadeStartTime <= 0.04f)
            //    {
            //        dataLine += ",Saccade";
            //   }
            //   lastGazePosition = eyePosition;
            //    lastGazeTime = Time.time;
            // }

            // Below writes the line
            writer.WriteLine(dataLine);

            // This part is what makes it wait for xx ms and then do it again (sample every 500 ms)
            yield return new WaitForSeconds(0.5f);
        }
    }

    // When the gameObject enters the trigger collider
    // (requires IsTrigger and a rigibody)
    void OnTriggerEnter(Collider other)
    {
        // Check if the collided object is the end button
        if (other.gameObject == pushButton)
        {
            // Stop collecting data and close the CSV file
            isCollecting = false;
            writer.Close();
        }
    }
}
