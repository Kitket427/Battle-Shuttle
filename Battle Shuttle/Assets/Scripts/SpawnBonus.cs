using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class SpawnBonus : MonoBehaviour
{
    [SerializeField] private GameObject[] bonuses;
    public bool boss;
    private void Start()
    {
        Invoke(nameof(Spawn), Random.Range(5f, 10f));
    }
    void Spawn()
    {
        if(boss == false)Instantiate(bonuses[Random.Range(0, bonuses.Length)], new Vector2(Random.Range(-140f, 140f), Random.Range(-70f, 70f)), transform.rotation);
        Invoke(nameof(Spawn), (Random.Range(20f, 30f) / (1 + PlayerPrefs.GetInt("Update10") * PlayerPrefs.GetInt("Update10On"))));
    }
}
