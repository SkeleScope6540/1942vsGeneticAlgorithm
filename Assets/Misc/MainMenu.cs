using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public InputField gaInputField;
    public void MainMenuButton()
    {
        SceneManager.LoadScene(0);
    }
    public void PlayButton()
    {
        SceneManager.LoadScene(1);
    }
    public void GAPlayButton()
    {
        if(gaInputField!=null)  GameObject.Find("PersistentVariables").GetComponent<DontDestroyComponentScript>().gaStarterCommandsList = gaInputField.text;
        SceneManager.LoadScene(2);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}

