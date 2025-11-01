using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using YG;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class Record : MonoBehaviour
{
    private Text recordText;
    void Start()
    {
        recordText = GetComponent<Text>();
        ResultRecord();
    }
    public void SetRecord(int record)
    {
        PlayerPrefs.SetInt("Record", record);
        ResultRecord();
    }
    public void ResultRecord()
    {
        recordText.text = "" + PlayerPrefs.GetInt("Record");
        YG2.SetLeaderboard("RecordLeaderB", PlayerPrefs.GetInt("Record"));
    }
}
