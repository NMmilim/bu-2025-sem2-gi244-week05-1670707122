using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waves;
    public WaveController waveControllers;

    private int currentWave;

    void Start()
    {
        currentWave = 0;   
        waveControllers.ChangeWave(waves[0]);
    }

    void Update()
    {
        if (waveControllers.IsCompleted())
        {
            currentWave++;
            if (currentWave < waves.Length)
            { 
                waveControllers.ChangeWave(waves[currentWave]); 
            }
        }
    }
}