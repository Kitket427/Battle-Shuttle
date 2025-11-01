using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossWithLifes : MonoBehaviour
{
    [SerializeField] private int life = 0;
    [SerializeField] private GameObject[] bosses;
    private void Start()
    {
        NextLife();
    }
    public void Next()
    {
        Invoke(nameof(NextLife), Random.Range(2f,3f));
    }
    void NextLife()
    {
        if(life < bosses.Length)Instantiate(bosses[life], transform.position, transform.rotation);
        life++;
        if (life >= 5) Invoke(nameof(Dead), 3f);
    }
    void Dead()
    {
        gameObject.SetActive(false);
    }

}
