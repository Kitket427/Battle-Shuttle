using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DamageLaser : MonoBehaviour
{
    private SpriteRenderer sprite;
    private BoxCollider2D boxCollider;
    private AudioSource sfx;
    private bool active = true;
    private Animator anim;
    private float rotate;
    private Vector2 vector;
    [SerializeField] private bool player, en, fire;
    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        sfx = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        if (fire == false)
        {
            rotate = Random.Range(-7f, 7f);
            vector = new Vector2(Random.Range(-7f, 7f), Random.Range(-7f, 7f));
            Invoke(nameof(Active), Random.Range(1f, 3f));
        }
        else Active();
    }
    private void OnEnable()
    {
        if(anim)
        {
            Active();
        }
    }
    void Active()
    {
        if (player == false) sprite.color = Color.white;
        else if(en == false)sprite.color = Color.cyan;
        else sprite.color = new Color(0,0.5f,1);
        boxCollider.enabled = true;
        sfx.Play();
        if (fire == false) Invoke(nameof(Dead), Random.Range(3f, 7f));
        anim.Play("Active");
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        ObjDamage obj = collision.gameObject.GetComponent<ObjDamage>();
        if (obj != null && active)
        {
            obj.Damage(2);
        }
    }
    private void Update()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + Time.deltaTime * rotate);
        transform.Translate(vector * Time.deltaTime);
    }
    void Dead()
    {
        Destroy(gameObject);
    }
}
