using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GameOver : MonoBehaviour
{
    [SerializeField] private Score score;
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject[] pauseOff;

    private void Start()
    {
        foreach (var item in pauseOff)
        {
            item.SetActive(false);
        }
        score.ScoreToPoints();
        Invoke(nameof(End), 5f);
    }
    void End()
    {
        anim.Play("End");
    }
}
