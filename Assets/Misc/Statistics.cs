using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Statistics : MonoBehaviour
{
    public Text score;
    public Text accuracy;
    public Text currentPlayer;

    public int currentScore = 0;
    public int missedShots = 0;
    public int hitShots = 0;
    public float accuracyValue = 0;
    public string playerName = "Human";

    void Start()
    {
        AdjustScore(currentScore);
        accuracy.text = "0%";
    }

    public void Reset()
    {
        currentScore = 0;
        missedShots = 0;
        hitShots = 0;
        accuracyValue = 0;
        accuracy.text = "0%";
        score.text = ""+0;
    }

    public void AdjustScore(int added)
    {
        currentScore += added;
        score.text = ""+currentScore;
    }

    public void MissedShot()
    {
        missedShots++;
        accuracyValue = (float)hitShots/(hitShots+missedShots)*100f;
        accuracy.text = accuracyValue+"%";
    }

    public void HitShot()
    {
        hitShots++;
        accuracyValue = (float)hitShots/(hitShots+missedShots)*100f;
        accuracy.text = accuracyValue+"%";
    }

    public void SetPlayerName(string s)
    {
        playerName = s;
        currentPlayer.text = playerName;
    }
}
