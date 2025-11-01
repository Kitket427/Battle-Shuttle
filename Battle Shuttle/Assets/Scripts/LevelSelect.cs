using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    private Animator anim;
    private int level;
    [SerializeField] private bool ad;
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void Select(int level)
    {
        this.level = level;
        if (!ad) anim.Play("End");
        else Level();
    }
    private void Level()
    {
        SceneManager.LoadScene(level);
    }
}
