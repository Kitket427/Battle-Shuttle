using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class OstSpeed : MonoBehaviour
{
    private AudioSource ost;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject[] players;
    private void Start()
    {
        ost = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if(PlayerPrefs.GetInt("TwoPlayers") == 1)
        {
            if (players[0].gameObject.activeInHierarchy) player = players[0];
            else if (players[1].gameObject.activeInHierarchy) player = players[1];
        }
        if(player.activeInHierarchy)
        {
            if (ost.pitch < 1) ost.pitch += Time.deltaTime / 3f;
            else ost.pitch = 1;
        }
        else
        {
            if (ost.pitch > 0) ost.pitch -= Time.deltaTime / 7f;
            else ost.pitch = 0;
        }
    }
}
