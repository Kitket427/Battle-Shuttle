using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class GameMode : MonoBehaviour
{
    [SerializeField] private GameObject[] twoPlayers;
    void Start()
    {
        if (PlayerPrefs.GetInt("TwoPlayers") == 1)
        {
            for (int i = 1; i < twoPlayers.Length; i++)
            {
                twoPlayers[i].SetActive(true);
            }
        }
        else twoPlayers[0].SetActive(true);
    }
}
