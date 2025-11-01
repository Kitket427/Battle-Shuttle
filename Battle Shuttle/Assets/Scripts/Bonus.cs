using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayerPrefs = RedefineYG.PlayerPrefs;
[System.Serializable]
enum BonusType
{
    live, bullets, shield, relooad, fire, laser
}
public class Bonus : MonoBehaviour
{
    [SerializeField] private BonusType type;
    [SerializeField] private GameObject[] players;
    [SerializeField] private GameObject bonus;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (players[0] != null || players[1] != null || players[2] != null)
        {
            if (type == BonusType.live)
            {
                if(PlayerPrefs.GetInt("TwoPlayers") != 1)
                {
                    if (players[0].activeInHierarchy || players[0].GetComponent<ObjDamage>().lives > 0)
                    {
                        players[0].GetComponent<ObjDamage>().Live();
                        if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) players[0].GetComponent<ObjDamage>().Live();
                    }
                    else
                    {
                        players[0].GetComponent<ObjDamage>().PlayerAlive();
                        if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) players[0].GetComponent<ObjDamage>().Live();
                    }
                }
                for (int i = 1; i < players.Length && PlayerPrefs.GetInt("TwoPlayers") == 1; i++)
                {
                    if (players[i].activeInHierarchy || players[i].GetComponent<ObjDamage>().lives > 0)
                    {
                        players[i].GetComponent<ObjDamage>().Live();
                        if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) players[i].GetComponent<ObjDamage>().Live();
                    }
                    else
                    {
                        players[i].GetComponent<ObjDamage>().PlayerAlive();
                        if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) players[i].GetComponent<ObjDamage>().Live();
                    }
                }
            }
            if (type == BonusType.shield)
            {
                foreach (var player in players)
                {
                    player.GetComponent<ObjDamage>().Shield();
                }
            }
            if (type == BonusType.bullets)
            {
                foreach (var player in players)
                {
                    player.GetComponent<ShuttleFire>().Bonus(true);
                    if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) player.GetComponent<ShuttleFire>().Bonus(true);
                }
            }
            if (type == BonusType.relooad)
            {
                foreach (var player in players)
                {
                    player.GetComponent<ShuttleFire>().Bonus(false);
                    if (PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On") > 0) player.GetComponent<ShuttleFire>().Bonus(false);
                }
            }
            if (type == BonusType.fire)
            {
                foreach (var player in players)
                {
                    player.GetComponent<ShuttleFire>().FireON();
                }
            }
            if (type == BonusType.laser)
            {
                foreach (var player in players)
                {
                    player.GetComponent<ShuttleFire>().LaserON();
                }
            }
            Instantiate(bonus, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
