using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyComponentScript : MonoBehaviour
{
    public string gaStarterCommandsList = "";
    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("dontDestroyOnLoad");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }
}
