using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FinalBoss : MonoBehaviour
{
    private Vector2 targetMove;
    private float rotate, rotateZ, moveX, moveY, speed;
    private Rigidbody2D rb;
    [SerializeField] private bool big;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        TargetPos();
        Rotate();
        if (big) speed = 0.17f;
        else speed = 1;
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(moveX, moveY) * 11;
    }
    private void Update()
    {
        if (big == false)
        {
            if (transform.position.x < targetMove.x)
            {
                if (moveX < 2) moveX += Time.deltaTime;
                else moveX = 2;
            }
            if (transform.position.y < targetMove.y)
            {
                if (moveY < 2) moveY += Time.deltaTime;
                else moveY = 2;
            }
            if (transform.position.x > targetMove.x)
            {
                if (moveX > -2) moveX -= Time.deltaTime;
                else moveX = -2;
            }
            if (transform.position.y > targetMove.y)
            {
                if (moveY > -2) moveY -= Time.deltaTime;
                else moveY = -2;
            }
        }
        transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + Time.deltaTime * rotate * speed);
        if (rotate > rotateZ + 1f) rotate -= Time.deltaTime * 11f;
        if (rotate < rotateZ - 1f) rotate += Time.deltaTime * 11f;
    }
    void TargetPos()
    {
        targetMove = new Vector2(Random.Range(-60f, 60f), Random.Range(-30f, 30f));
        Invoke(nameof(TargetPos), Random.Range(1f, 11f));
    }
    void Rotate()
    {
        rotateZ = Random.Range(-22f, 22f);
        Invoke(nameof(Rotate), Random.Range(2f, 22f));
    }
}
