using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

//using Tobii.XR;

/// <summary>
/// This DataCollector records position of each hidden object (the ones used for building the structure)
/// every 20 milisecond, it collects event of each object (grasped/released), local gaze position (xyz) which is gaze in relation to each object
/// It tracks global eye gaze: origin and xyz coordinates, saccades, and fixation -> this can be used to determine scanpaths if necessary
/// Values for saccades and fixations are taken from here https://developer.tobii.com/xr/learn/eye-behavior/eye-movements/ 
/// </summary>
public class DataCollector : MonoBehaviour
{
    public GameObject[] hiddenElements;
    public GameObject leftController;
    public GameObject rightController;
    public GameObject pushButton; // to end the game so the data gets saved
    private string participantID;
    private bool isCollecting = false;
    private StreamWriter writer;
    private Dictionary<GameObject, string> objectEventDict = new Dictionary<GameObject, string>();
    //private Vector3 lastGazePosition;
    //private float lastGazeTime;
    //private float saccadeStartTime;
    //private bool isSaccade = false;

    void Start()
    {
        // participant Id
        participantID = Guid.NewGuid().ToString();

        // Create a new CSV file with the participant ID as the name
        writer = new StreamWriter(Application.persistentDataPath + "/" + participantID + ".csv", true);

        // Write the header line to the CSV file
        string header = "EpochTime,UTCTime,HandUsed";
        foreach (GameObject element in hiddenElements)
        {
            //header += "," + element.name + "PosX," + element.name + "PosY," + element.name + "PosZ," + element.name + "Event";
            //header += "," + element.name + "GazePosX," + element.name + "GazePosY," + element.name + "GazePosZ";
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = element.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            objectEventDict[element] = "None";
            grabInteractable.selectExited.AddListener((interactor) => {
                objectEventDict[element] = "Released";
            });
            grabInteractable.selectEntered.AddListener((interactor) => {
                objectEventDict[element] = "Grasped";
            });
        }
        //header += ",WorldGazeOriginX,WorldGazeOriginY,WorldGazeOriginZ,WorldGazeDirectionX,WorldGazeDirectionY,WorldGazeDirectionZ,FixationPointX,FixationPointY,FixationPointZ,Saccade";
        writer.WriteLine(header);

        // Start the data collection immediately (the UI button didn't work, this works and nothing breaks)
        isCollecting = true;
        StartCoroutine(CollectData());
    }

    IEnumerator CollectData()
    {
        while (isCollecting)
        {
            //// Record the position of each hidden element every 20 milliseconds
            ///
            string dataLine = ((int)(Time.time * 1000)).ToString(); 
            dataLine += "," + DateTime.UtcNow.ToString("o"); 
            dataLine += "," + (leftController.activeSelf ? "Left" : "Right");
            //TobiiXR_EyeTrackingData eyeTrackingData = TobiiXR.GetEyeTrackingData(TobiiXR_TrackingSpace.World);
            //Vector3 eyePosition = eyeTrackingData.GazeRay.Origin;
            //Vector3 eyeDirection = eyeTrackingData.GazeRay.Direction;
            foreach (GameObject element in hiddenElements)
            {
                Vector3 position = element.transform.position;
                //Vector3 gazePosition = element.transform.InverseTransformPoint(eyePosition);
                //dataLine += "," + position.x + "," + position.y + "," + position.z + "," + objectEventDict[element];
                //dataLine += "," + gazePosition.x + "," + gazePosition.y + "," + gazePosition.z;
            }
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
            writer.WriteLine(dataLine);

            yield return new WaitForSeconds(0.02f);
        }
    }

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
