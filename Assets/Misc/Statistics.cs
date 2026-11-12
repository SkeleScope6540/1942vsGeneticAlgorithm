using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Statistics : MonoBehaviour
{
    public Text score;
    public Text accuracy;
    public Text status;
    public Text currentPlayer;

    public int currentScore = 0;
    public int missedShots = 0;
    public int hitShots = 0;
    public string playerStatus = "Alive";
    public string playerName = "Human";

    void Start()
    {
        AdjustScore(currentScore);
        accuracy.text = "0%";
    }

    public void AdjustScore(int added)
    {
        currentScore += added;
        score.text = ""+currentScore;
    }

    public void MissedShot()
    {
        missedShots++;
        accuracy.text = ""+((float)hitShots/(hitShots+missedShots))*100f+"%";
    }

    public void HitShot()
    {
        hitShots++;
        accuracy.text = ""+(float)hitShots/(hitShots+missedShots)*100f+"%";
    }

    public void SetStatus(string s)
    {
        playerStatus = s;
        status.text = playerStatus;
    }

    public void SetPlayerName(string s)
    {
        playerName = s;
        currentPlayer.text = playerName;
    }
}
