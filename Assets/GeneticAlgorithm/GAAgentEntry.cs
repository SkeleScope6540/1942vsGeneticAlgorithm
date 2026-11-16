using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GAAgentEntry
{
    //Deve salvare generazione, ciclo, comandi, posizione, vite, punteggio, precisione (colpi a segno e mancati)
    public int generation = 1;
    public int cycle = 1;
    public string commands = "";
    public Vector2 position = new Vector2(0,-4);
    public int lives = 3;
    public int score = 0;
    public int hitShots = 0;
    public int missedShots = 0;

    public GAAgentEntry(int g, int c, string cm, Vector2 p, int l, int s, int hs, int ms)
    {
        generation = g;
        cycle = c;
        commands = cm;
        position = p;
        lives = l;
        score = s;
        hitShots = hs;
        missedShots = ms;
    }

    public void SetValues(int g, int c, string cm, Vector2 p, int l, int s, int hs, int ms)
    {
        generation = g;
        cycle = c;
        if (cm != null) commands = cm;
        position = p;
        lives = l;
        score = s;
        hitShots = hs;
        missedShots = ms;
    }
}
