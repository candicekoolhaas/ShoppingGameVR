using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class readLists : MonoBehaviour
{
    public List<List<string>> allShoppingLists = new List<List<string>>();

    void Awake()
    {
        ReadCSVFile();
    }

    void ReadCSVFile()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "shoppingLists.csv");

        using (StreamReader strReader = new StreamReader(path))
        {
            bool isFirstLine = true;

            while (!strReader.EndOfStream)
            {
                string line = strReader.ReadLine();

                if (isFirstLine)
                {
                    isFirstLine = false;
                    continue;
                }

                var values = line.Split(new char[] { ',', ';', '\t' });

                for (int i = 0; i < values.Length; i++)
                {
                    if (allShoppingLists.Count <= i)
                    {
                        allShoppingLists.Add(new List<string>());
                    }

                    allShoppingLists[i].Add(values[i]);
                }
            }
        }

        Debug.Log("Loaded " + allShoppingLists.Count + " shopping lists");
    }
}