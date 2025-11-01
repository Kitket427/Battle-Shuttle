using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnLaser : MonoBehaviour
{
    [SerializeField] private GameObject[] laser;
    [SerializeField] private float time, seconds;
    [SerializeField] private bool enemy;
    public int level;
    private void OnEnable()
    {
        Invoke(nameof(Spawn), time + Random.Range(0f, seconds));
        if(level > 29)
        {
            for(int i = 0; i < Random.Range(level/60, level/30); i++)
            {
                Invoke(nameof(Spawn), time + Random.Range(0f, seconds));
            }
        }
    }
    void Spawn()
    {
        if(enemy) Instantiate(laser[Random.Range(0, laser.Length)], transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
        else Instantiate(laser[Random.Range(0, laser.Length)], new Vector2(Random.Range(-140f, 140f), Random.Range(-70f, 70f)), Quaternion.Euler(0, 0, Random.Range(0, 360)));
        Invoke(nameof(Spawn), Random.Range(0f, seconds));
    }
    private void OnDisable()
    {
        CancelInvoke();
    }
}
