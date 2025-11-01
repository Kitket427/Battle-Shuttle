using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class ObjDamage : MonoBehaviour
{
    public int lives;
    [SerializeField] private int hp;
    private int startHp;
    private AudioSource sfx;
    [SerializeField] private GameObject effect;
    [SerializeField] private Material[] materials;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject shield;
    private bool damOff, dead, damTake;
    [SerializeField] private Image bar;
    [SerializeField] private Text livesText;
    [SerializeField] private Score score;
    [SerializeField] private int points;
    public int level;
    [SerializeField] private GameObject warning;
    [SerializeField] private GameObject gameOver, otherPlayer;
    [SerializeField] private bool player;
    [SerializeField] private int playerID;

    private BossWithLifes bossWithLifes;
    [SerializeField] private bool lifeForBoss;
    private void Start()
    {
        if (lives > 0)
        {
            lives = PlayerPrefs.GetInt("Update0");
            hp = PlayerPrefs.GetInt("Update1") * 2 / PlayerPrefs.GetInt("Pl" + playerID);
            UIActive();
        }
        sfx = GetComponent<AudioSource>();
        hp += Random.Range(level * hp / 30, level * hp / 10);
        if (bar != null && lives == 0 && PlayerPrefs.GetInt("TwoPlayers") == 1) hp += hp;
        startHp = hp;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (lifeForBoss) bossWithLifes = FindObjectOfType<BossWithLifes>();
    }
    private void OnEnable()
    {
        if(shield)
        {
            shield.SetActive(true);
            damOff = true;
        }
        Invoke(nameof(ShieldOff), 6f);
        if(bar)UIActive();
        CancelInvoke(nameof(Healing));
    }
    void UIActive()
    {
        bar.fillAmount = hp * 1f / startHp * 1f;
        if(livesText)livesText.text = "x" + lives;
    }
    void ShieldOff()
    {
        if (shield)
        {
            shield.SetActive(false);
            damOff = false;
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        Damage(1);
    }
    public void Damage(int damage)
    {
        if (damOff == false && (damage == 1 || damage != 1 && damTake == false))
        {
            if(sfx && sfx.clip)sfx.Play();
            hp -= damage;
            CancelInvoke(nameof(Return));
            spriteRenderer.material = materials[0];
            Invoke(nameof(Return), 0.1f);
            if(damage != 1)
            {
                Invoke(nameof(Laser), 0.2f);
                damTake = true;
            }
            if (player && PlayerPrefs.GetInt("Update12") * PlayerPrefs.GetInt("Update12On") > 0)
            {
                CancelInvoke(nameof(Healing));
                Invoke(nameof(Healing), 7f);
            }
        }
        if (bar) UIActive();
        if (hp <= 0 && dead == false)
        {
            if (warning) warning.SetActive(false);
            CancelInvoke(nameof(ShieldOff));
            if (lives > 0)
            {
                lives--;
                Invoke(nameof(PlayerAlive), Random.Range(2f, 2.8f));
            }
            else if(gameOver && (otherPlayer == null || otherPlayer.activeInHierarchy == false))
            {
                Invoke(nameof(GameOver), 3);
            }
            Instantiate(effect, transform.position, transform.rotation);
            if (score)
            {
                if (bar == null && lives == 0 && PlayerPrefs.GetInt("TwoPlayers") == 1) points /= 2;
                score.ScoreAdd(points);
            }
            if (bossWithLifes) bossWithLifes.Next();
            gameObject.SetActive(false);
            dead = true;
        }
    }
    void Healing()
    {
        hp++;
        if(hp < startHp)
        {
            Invoke(nameof(Healing), 10f / startHp*1f);
        }
        UIActive();
    }
    void Return()
    {
        spriteRenderer.material = materials[1];
    }
    void Laser()
    {
        damTake = false;
    }
    public void PlayerAlive()
    {
        hp = startHp;
        transform.position = new Vector2(0, 0);
        gameObject.SetActive(true);
        dead = false;
    }
    void GameOver()
    {
        if(otherPlayer == null || otherPlayer.activeInHierarchy == false) gameOver.SetActive(true);
    }
    public void Live()
    {
        lives++;
        UIActive();
    }
    public void Shield()
    {
        CancelInvoke(nameof(ShieldOff));
        shield.SetActive(true);
        damOff = true;
        Invoke(nameof(ShieldOff), 15f * (1 + PlayerPrefs.GetInt("Update13") * PlayerPrefs.GetInt("Update13On")));
    }
    private void Update()
    {
        if(shield && (transform.position.x > 160 || transform.position.x < -160 || transform.position.y < -90 || transform.position.y > 90))
        {
            damOff = false;
            damTake = false;
            Damage(9999);
        }
    }
}
