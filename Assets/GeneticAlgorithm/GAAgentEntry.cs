using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GAAgentEntry
{
    //Deve salvare generazione, ciclo, comandi, posizione, vite, punteggio, precisione (colpi a segno e mancati)
    public int generation = 1;
    public int cycle = 1;
    public float fitness = 0;
    public string commands = "";
    public int lives = 3;
    public int score = 0;
    public int hitShots = 0;
    public int missedShots = 0;

    public GAAgentEntry(){}

    public GAAgentEntry(int g, int c, float f, string cm, int l, int s, int hs, int ms)
    {
        generation = g;
        cycle = c;
        fitness = f;
        commands = cm;
        lives = l;
        score = s;
        hitShots = hs;
        missedShots = ms;
    }

    public GAAgentEntry GAAgentEntryFromPrefab(GAAgentEntry gA)
    {
        return new GAAgentEntry(gA.generation, gA.cycle, gA.fitness, gA.commands, gA.lives, gA.score, gA.hitShots, gA.missedShots);
    }

    public void SetValues(int g, int c, int f, string cm, int l, int s, int hs, int ms)
    {
        generation = g;
        cycle = c;
        fitness = f;
        if (cm != null) commands = cm;
        lives = l;
        score = s;
        hitShots = hs;
        missedShots = ms;
    }
}
