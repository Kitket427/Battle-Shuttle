using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bosspawner : MonoBehaviour
{
    [SerializeField] private GameObject[] bosses;
    private int number;
    private void Start()
    {
        number = Random.Range(0, bosses.Length);
    }
    public void Spawn()
    {
        int boss = number;
        while (boss == number) boss = Random.Range(0, bosses.Length);
        number = boss;
        Instantiate(bosses[boss], bosses[boss].transform.position, transform.rotation);

        //Instantiate(bosses[2], bosses[2].transform.position, transform.rotation);
    }
}
