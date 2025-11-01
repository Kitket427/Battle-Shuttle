using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class Score : MonoBehaviour
{
    private int score, count;
    [SerializeField] private GameObject player, record, player1, player2;
    [SerializeField] private Text scoreText;
    public bool boss;
    private bool recordInLB;
    void Start()
    {
        InvokeRepeating(nameof(ScoreTime), 1f,1f);
        score = 0;
        count = 1;
        ScoreAdd(0);
    }
    void ScoreTime()
    {
        if(boss == false) ScoreAdd(1);
    }
    public void ScoreAdd(int points)
    {
        if (player.activeInHierarchy || player1.activeInHierarchy || player2.activeInHierarchy || points == 500 || points == 2000 || points == 3000) score += points * count;
        if (points == 500 || points == 2000 || points == 3000) count++;
        scoreText.text = "" + score;
        if(score > PlayerPrefs.GetInt("Record"))
        {
            PlayerPrefs.SetInt("Record", score);
            record.SetActive(true);
            recordInLB = true;
        }
    }
    public void ScoreToPoints()
    {
        PlayerPrefs.SetInt("Points", PlayerPrefs.GetInt("Points") + score * (1 + PlayerPrefs.GetInt("Update11") * PlayerPrefs.GetInt("Update11On")));
    }
    private void OnDisable()
    {
        if (recordInLB) YG2.SetLeaderboard("RecordLeaderB", score);
        PlayerPrefs.Save();
    }
}
