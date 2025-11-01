using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayerPrefs = RedefineYG.PlayerPrefs;

[System.Serializable]
struct Enemy
{
    public GameObject enemy;
    public int power;
}
public class SpawnerEnemies : MonoBehaviour
{
    [SerializeField] private Enemy[] enemies;
    [SerializeField] private GameObject[] bosses, fireObj, enemyObj, enemyLaser, bossLaser, finalBoss;
    [SerializeField] private GameObject bossbar, finalbar;
    [SerializeField] private int power, next, levelToBoss, bossNext, finalBossReady;
    private bool boss;
    [SerializeField] private Score score;
    [SerializeField] private SpawnBonus spawnBonus;
    [SerializeField] private GameObject final, after, lasers;
    private void Start()
    {
        power = 1;
        finalBossReady = 4;
        next = power;
        if (PlayerPrefs.GetInt("TwoPlayers") == 1) power++;
        Invoke(nameof(CheckPower), Random.Range(5f, 10f));
        levelToBoss = Random.Range(9, 12);
        bossNext = Random.Range(0, bosses.Length);

        //next = Random.Range(33, 44);
        //levelToBoss = 2;
        //finalBossReady = 0;
    }
    void CheckPower()
    {
        int en = 1;
        if (next >= 3) en = 2;
        if (next >= 7) en = 4;
        if (next >= 12) en = 7;
        if (next >= 21) en = 13;

        int n = Random.Range(0, en);
        while (enemies[n].power > power && n > 0)
        {
            n--;
        }
        Spawn(n);
    }
    void Spawn(int n)
    {
        if (Random.Range(0, 2) == 0) Instantiate(enemies[n].enemy, new Vector2(-180, Random.Range(-80f, 80f)), transform.rotation);
        else Instantiate(enemies[n].enemy, new Vector2(180, Random.Range(-80f, 80f)), transform.rotation);
        power -= enemies[n].power;
        if (power <= 0) Next();
        else Invoke(nameof(CheckPower), Random.Range(0f, 2f));
    }
    void Next()
    {
        levelToBoss--;
        if (levelToBoss == 0)
        {
            boss = true;
        }
        if (boss == false)
        {
            power = ++next;
            if (PlayerPrefs.GetInt("TwoPlayers") == 1) power *= 2;
            Invoke(nameof(CheckPower), Random.Range(10f, 15f));
            if (next > 30)
            {
                foreach (Enemy enemy in enemies)
                {
                    enemy.enemy.GetComponent<ShuttleFire>().level = next - 30;
                    enemy.enemy.GetComponent<ObjDamage>().level = next - 30;
                }
                foreach (GameObject laser in enemyLaser)
                {
                    laser.GetComponent<SpawnLaser>().level = next - 30;
                }
            }
            foreach (GameObject boss in bosses)
            {
                boss.GetComponent<ObjDamage>().level = next;
            }
            foreach (GameObject boss in finalBoss)
            {
                boss.GetComponent<ObjDamage>().level = next;
            }
            foreach (GameObject fire in fireObj)
            {
                fire.GetComponent<ShuttleFire>().level = next;
            }
            foreach (GameObject enemy in enemyObj)
            {
                enemy.GetComponent<ObjDamage>().level = next;
                enemy.GetComponent<ShuttleFire>().level = next;
            }
            foreach (GameObject laser in bossLaser)
            {
                laser.GetComponent<SpawnLaser>().level = next;
            }

        }
        else Invoke(nameof(SpawnBoss), Random.Range(10f, 15f));
        Invoke(nameof(FindEnemy), 1f);
    }
    void FindEnemy()
    {
        if(FindObjectOfType<EnemyShuttle>())
        {
            Invoke(nameof(FindEnemy), 1f);
            Debug.Log("Find Enemy");
        }
        else
        {
            CancelInvoke(nameof(FindEnemy));
            if (boss == false)
            {
                CancelInvoke(nameof(CheckPower));
                Invoke(nameof(CheckPower), 1);
                score.boss = false;
                spawnBonus.boss = false;
            }
            else
            {
                CancelInvoke(nameof(SpawnBoss));
                Invoke(nameof(SpawnBoss), 1);
            }
            bossbar.SetActive(false);
            finalbar.SetActive(false);
            lasers.SetActive(true);
            if(final.activeInHierarchy) after.SetActive(true);
            Debug.Log("No Find Enemy " + boss);
        }
    }
    void SpawnBoss()
    {
        CancelInvoke(nameof(FindEnemy));
        score.boss = true;
        if (finalBossReady > 0)
        {
            spawnBonus.boss = true;
            int bossBattle = bossNext;
            while (bossBattle == bossNext)
            {
                bossBattle = Random.Range(0, bosses.Length);
            }
            Instantiate(bosses[bossBattle], new Vector2(0, -111), transform.rotation);
            bossNext = bossBattle;
            Invoke(nameof(FindEnemy), 1f);
            bossbar.SetActive(true);
            levelToBoss = Random.Range(6, 9);
            power = ++next;
            boss = false;
            finalBossReady--;
        }
        else
        {
            after.SetActive(false);
            spawnBonus.boss = true;
            final.SetActive(true);
            lasers.SetActive(false);
            Invoke(nameof(FindEnemy), 10f);
            levelToBoss = Random.Range(6, 9);
            power = ++next;
            boss = false;
            finalBossReady = 4;
        }
    }
}
