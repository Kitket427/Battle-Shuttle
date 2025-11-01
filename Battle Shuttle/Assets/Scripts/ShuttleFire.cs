using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.IK;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class ShuttleFire : MonoBehaviour
{
    [Header("Updates")]
    [SerializeField] private int updateBullet;
    [SerializeField] private int updateReload;
    private bool active = true;
    [SerializeField] private bool autofire;
    [Header("Other")]
    [SerializeField] private float firePerSeconds;
    [SerializeField] private float fireTime, randomFire, reloadTime, randomReload;
    private float reload, fireOnBonus = 1;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject effect;
    [SerializeField] private GameObject warning;
    public int level;
    [SerializeField] private GameObject laser, update1, update2, update4, laserShow;
    private int laserUpdate;
    [SerializeField] private ShuttleMove move;
    [SerializeField] private bool moveR;
    [SerializeField] private int playerID;
    private void Start()
    {
        if(randomFire == 0)
        {
            updateBullet = PlayerPrefs.GetInt("Update4");
            updateReload = PlayerPrefs.GetInt("Update5");
            if (update1 && PlayerPrefs.GetInt("Update6") * PlayerPrefs.GetInt("Update6On") > 0) update1.SetActive(true);
            if (update2 && PlayerPrefs.GetInt("Update7") * PlayerPrefs.GetInt("Update7On") > 0) update2.SetActive(true);
            if (update4 && PlayerPrefs.GetInt("Update9") * PlayerPrefs.GetInt("Update9On") > 0) update4.SetActive(true);
            if(laser) laserUpdate = PlayerPrefs.GetInt("Update8") * PlayerPrefs.GetInt("Update8On");
        }
    }
    private void OnEnable()
    {
        if (randomFire > 0)
        {
            updateReload += Random.Range((1 + updateReload) *  level / 12, (1 + updateReload) * level / 4);
            updateBullet += Random.Range((1 + updateBullet) * level / 45, (1 + updateBullet) * level / 15);

            reload = Random.Range(reloadTime, reloadTime + randomReload);
            float rand = Random.Range(1f, 2f);
            Invoke(nameof(AIFire), rand+0.7f);
            Invoke(nameof(Warning), rand);
        }
    }
    void Update()
    {
        if(active && (Input.GetKey(KeyCode.Space) || autofire) && randomFire == 0)
        {
            Fire();
        }
        if((Input.GetKey(KeyCode.Space) || autofire) && randomFire == 0)
        {
            if (laserUpdate > 0) laser.SetActive(true);
        }
        else
        {
            if (laserUpdate > 0) laser.SetActive(false);
        }
    }
    void Fire()
    {
        if (active)
        {
            if (updateBullet + fireOnBonus-1 == 0) Instantiate(bullet, transform.position, transform.rotation);
            else
            {
                int bullets = updateBullet;
                if (fireOnBonus > 1)
                {
                    if (updateBullet == 0) bullets = 2;
                    else
                    {
                        bullets++;
                        bullets *= 3;
                        bullets--;
                    }
                }
                for (int i = 0; i <= bullets; i++)
                {
                    float aim = -20 / (1 + bullets / 4f) * bullets + i * 40 / (1 + bullets / 4f);
                    Instantiate(bullet, transform.position, Quaternion.Euler(0,0, transform.eulerAngles.z + aim));
                }
            }
            Instantiate(effect, transform.position, transform.rotation);
            if(randomFire > 0) Invoke(nameof(Reload), 1f / (firePerSeconds + updateReload) * (1 + updateBullet/2f) / fireOnBonus);
            else Invoke(nameof(Reload), 1f / (firePerSeconds + updateReload) * (1 + updateBullet / 2f) / fireOnBonus / PlayerPrefs.GetInt("Pl" + playerID));
            active = false;
        }
    }
    void Reload()
    {
        active = true;
    }
    void Warning()
    {
        warning.SetActive(true);
        if (move)
        {
            move.noRotate = true;
            if(moveR && Random.Range(0,2) == 0) move.noRotate = false;  
        }
    }
    void AIFire()
    {
        Invoke(nameof(AIReload), Random.Range(fireTime, fireTime + randomFire));
        InvokeRepeating(nameof(Fire), 0.1f, 0.1f);
        if (laser) laser.SetActive(true);
    }
    void AIReload()
    {
        if (move) move.noRotate = false;
        warning.SetActive(false);
        reload = Random.Range(reloadTime, reloadTime + randomReload);
        Invoke(nameof(AIFire), reload);
        Invoke(nameof(Warning), reload - 0.7f);
        CancelInvoke(nameof(Fire));
        if (laser) laser.SetActive(false);
    }
    private void OnDisable()
    {
        CancelInvoke();
        if(laserShow)LaserOFF();
        FireOFF();
        active = true;
    }
    public void Bonus(bool bullet)
    {
        if (bullet) updateBullet++;
        else updateReload++;
    }
    public void FireON()
    {
        CancelInvoke(nameof(FireOFF));
        fireOnBonus = 2;
        Invoke(nameof(FireOFF), 15f * (1 + PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On")));
    }
    public void FireOFF()
    {
        fireOnBonus = 1;
    }
    public void LaserON()
    {
        CancelInvoke(nameof(LaserOFF));
        laserShow.SetActive(true);
        Invoke(nameof(LaserOFF), 7f * (1 + PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On")));
    }
    public void LaserOFF()
    {
        laserShow.SetActive(false);
    }
}
