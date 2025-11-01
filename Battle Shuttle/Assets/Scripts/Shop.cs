using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using YG;
using PlayerPrefs = RedefineYG.PlayerPrefs;

[System.Serializable]
struct Slot
{
    public int count;
    public int cost;
    public Text countext;
    public Text costext;
}
public class Shop : MonoBehaviour
{
    [SerializeField] private int points;
    [SerializeField] private Text pointext;
    [SerializeField] private Slot[] slots;
    [SerializeField] private GameObject[] textOnBuying;
    [SerializeField] private GameObject shopReady;
    [SerializeField] private AudioSource[] sfx;
    private int numberSelect;
    [SerializeField] private Record record;
    [SerializeField] private GameObject warning, pl1, pl2;
    [SerializeField] private Image[] buttons;

    private string rewardID = "Update";
    private string sellID = "Sell";
    private void Start()
    {
        //PlayerPrefs.SetInt("Points", 99999);
        if (!PlayerPrefs.HasKey("Update6On"))
        {
            for (int i = 6; i < slots.Length; i++) PlayerPrefs.SetInt("Update" + i + "On", 1);
        }
        textOnBuying[10].SetActive(false);
        textOnBuying[11].SetActive(false);
        pl1.SetActive(false);
        pl2.SetActive(false);
        if (PlayerPrefs.GetInt("TwoPlayers") == 1)
        {
            textOnBuying[11].SetActive(true);
            pl2.SetActive(true);
        }
        else
        {
            textOnBuying[10].SetActive(true);
            pl1.SetActive(true);
        }
        if(PlayerPrefs.HasKey("Update0") == false)
        {
            PlayerPrefs.SetInt("Points", 4000);
            for (int i = 2; i < 8; i++) PlayerPrefs.SetInt("Update" + i, 0);
            PlayerPrefs.SetInt("Update0", 1);
            PlayerPrefs.SetInt("Update1", 3);
        }
        points = PlayerPrefs.GetInt("Points");
        pointext.text = "" + points;
        for (int i = 0; i < 6; i++)
        {
            slots[i].cost = 500;
            for(int j = 0; j < PlayerPrefs.GetInt("Update" + i); j++)
            {
                if(j < 3) slots[i].cost += 500;
                else if (j < 7)slots[i].cost += 2000;
                else slots[i].cost += 5000;
            }
            slots[i].countext.text = "" + PlayerPrefs.GetInt("Update" + i);
            slots[i].costext.text = "" + slots[i].cost;
        }
        for(int i = 6; i < slots.Length; i++)
        {
            textOnBuying[i + 6].SetActive(true);
            textOnBuying[i + 14].SetActive(false);
            textOnBuying[i + 22].SetActive(false);
            if (PlayerPrefs.GetInt("Update" + i) > 0)
            {
                textOnBuying[i + 6].SetActive(false);
                if (PlayerPrefs.GetInt("Update" + i + "On") > 0) textOnBuying[i + 14].SetActive(true);
                else textOnBuying[i + 22].SetActive(true);
            }
            slots[i].cost = Random.Range(9000, 90000);
            slots[i].costext.text = "" + slots[i].cost;
        }
        bool w = false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (points >= slots[i].cost)
            {
                w = true;
            }
        }
        warning.SetActive(w);
    }
    public void Shoping(int number)
    {
        if(points >= slots[number].cost)
        {
            ShopReady(number);
        }
        else
        {
            sfx[0].Play();
            textOnBuying[8].GetComponent<Text>().color = Color.red;
            textOnBuying[9].GetComponent<Text>().color = Color.red;
            CancelInvoke(nameof(Return));
            Invoke(nameof(Return), 0.3f);
        }
    }
    void Return()
    {
        textOnBuying[8].GetComponent<Text>().color = Color.cyan;
        textOnBuying[9].GetComponent<Text>().color = Color.cyan;
    }
    void ShopReady(int number)
    {
        shopReady.SetActive(true);
        if(number < 6) textOnBuying[number].SetActive(true);
        else textOnBuying[6].SetActive(true);
        numberSelect = number;
    }
    public void No()
    {
        shopReady.SetActive(false);
        if (numberSelect < 6) textOnBuying[numberSelect].SetActive(false);
        else textOnBuying[6].SetActive(false);
    }
    public void Yes()
    {
        sfx[1].Play();
        points -= slots[numberSelect].cost;
        pointext.text = "" + points;
        PlayerPrefs.SetInt("Points", points);
        PlayerPrefs.SetInt("Update" + numberSelect, (PlayerPrefs.GetInt("Update" + numberSelect) + 1));
        if (numberSelect < 6)
        {
            int j = PlayerPrefs.GetInt("Update" + numberSelect);
            if (j < 4) slots[numberSelect].cost += 500;
            else if (j < 8) slots[numberSelect].cost += 2000;
            else slots[numberSelect].cost += 5000;
            slots[numberSelect].countext.text = "" + PlayerPrefs.GetInt("Update" + numberSelect);
            slots[numberSelect].costext.text = "" + slots[numberSelect].cost;
            Reload();
            slots[numberSelect].countext.color = Color.white;
            slots[numberSelect].costext.color = Color.white;
            buttons[numberSelect].color = Color.white;
            CancelInvoke(nameof(Reload));
            Invoke(nameof(Reload), 1.2f);
        }
        else
        {
            textOnBuying[numberSelect + 6].SetActive(false);
            textOnBuying[numberSelect + 14].SetActive(true);
            PlayerPrefs.SetInt("Update" + numberSelect + "On", 1);
        }
        No();
        bool w = false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (points >= slots[i].cost)
            {
                w = true;
            }
        }
        warning.SetActive(w);
        PlayerPrefs.Save();
    }
    void Reload()
    {
        for (int i = 0; i < 6; i++)
        {
            slots[i].countext.color = Color.cyan;
            slots[i].costext.color = Color.cyan;
            buttons[i].color = Color.cyan;
        }
    }
    public void Players(int p)
    {
        PlayerPrefs.SetInt("TwoPlayers", p);
        pl1.SetActive(false);
        pl2.SetActive(false);
        if(p > 0) pl2.SetActive(true);
        else pl1.SetActive(true);
        PlayerPrefs.Save();
    }
    private void OnEnable()
    {
        YG2.onRewardAdv += ADForUpdate;
    }
    private void OnDisable()
    {
        YG2.onRewardAdv -= ADForUpdate;
    }
    public void MyRewardAdvShow(string id)
    {
        YG2.RewardedAdvShow(id);
    }
    private void ADForUpdate(string id)
    {
        if (id == rewardID)
        {
            sfx[1].Play();
            numberSelect = Random.Range(0, 6);
            PlayerPrefs.SetInt("Update" + numberSelect, (PlayerPrefs.GetInt("Update" + numberSelect) + 1));
            int j = PlayerPrefs.GetInt("Update" + numberSelect);
            if (j < 4) slots[numberSelect].cost += 500;
            else if (j < 8) slots[numberSelect].cost += 2000;
            else slots[numberSelect].cost += 5000;
            slots[numberSelect].countext.text = "" + PlayerPrefs.GetInt("Update" + numberSelect);
            slots[numberSelect].costext.text = "" + slots[numberSelect].cost;
            Reload();
            slots[numberSelect].countext.color = Color.white;
            slots[numberSelect].costext.color = Color.white;
            buttons[numberSelect].color = Color.white;
            CancelInvoke(nameof(Reload));
            Invoke(nameof(Reload), 1.2f);
            bool w = false;
            for (int i = 0; i < slots.Length; i++)
            {
                if (points >= slots[i].cost)
                {
                    w = true;
                }
            }
            warning.SetActive(w);
            PlayerPrefs.Save();
        }
        if(id == sellID)
        {
            for(int i = 0; i < 6; i++)
            {
                int up = 0;
                if (i == 0) up = 1;
                if (i == 1) up = 3;
                int sellUp = PlayerPrefs.GetInt("Update" + i);
                while (sellUp > up)
                {
                    Debug.Log(i + " Update Down " + points + " " + sellUp);
                    if (sellUp < 4) slots[i].cost -= 500;
                    else if (sellUp < 8) slots[i].cost -= 2000;
                    else slots[i].cost -= 5000;
                    points += slots[i].cost;
                    sellUp--;
                }
                PlayerPrefs.SetInt("Update" + i, up);
            }
            PlayerPrefs.SetInt("Points", points);
            Start();
        }
        PlayerPrefs.Save();
    }
    public void ResetAll()
    {
        float ost = PlayerPrefs.GetFloat("OST");
        float sfx = PlayerPrefs.GetFloat("SFX");
        PlayerPrefs.DeleteAll();
        Start();
        PlayerPrefs.SetFloat("OST", ost);
        PlayerPrefs.SetFloat("SFX", sfx);
        PlayerPrefs.SetInt("Record", 0);
        record.ResultRecord();
        PlayerPrefs.Save();
    }
    public void UpdateSelect(int update)
    {
        numberSelect = update;
        textOnBuying[numberSelect + 30].SetActive(true);
    }
    public void UpdateOnOff(int switching)
    {
        PlayerPrefs.SetInt("Update" + numberSelect + "On", switching);
        if(switching == 1)
        {
            textOnBuying[numberSelect + 22].SetActive(false);
            textOnBuying[numberSelect + 14].SetActive(true);
        }
        else
        {
            textOnBuying[numberSelect + 14].SetActive(false);
            textOnBuying[numberSelect + 22].SetActive(true);
        }
        textOnBuying[numberSelect + 30].SetActive(false);
        PlayerPrefs.Save();
    }
    public void SetPlayerA(int playerID)
    {
        PlayerPrefs.SetInt("Pl" + playerID, 1);
    }
    public void SetPlayerB(int playerID)
    {
        PlayerPrefs.SetInt("Pl" + playerID, 2);
    }
}
