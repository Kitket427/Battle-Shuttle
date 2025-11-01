using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
using PlayerPrefs = RedefineYG.PlayerPrefs;
using YG;
public class ShuttleMove : MonoBehaviour
{
    [Header("Updates")]
    [SerializeField] private int updateSpeed;
    [SerializeField] private int updateRotate;
    private Rigidbody2D rb;
    [Header("Other")]
    [SerializeField] private float speedMove;
    [SerializeField] private float speedRotate, timeffect, rotate, rotateZ, offset;
    [SerializeField] private GameObject effect;
    [SerializeField] private bool auto, random, randomSpawn;
    [SerializeField] private Transform target;
    [SerializeField] private Transform[] players;
    [SerializeField] private int player;

    [SerializeField] private Joystick joystick;
    public bool joy, joyBoost, noRotate;
    void Start()
    {
        if (joystick && (YG2.envir.isMobile || YG2.envir.isTablet)) joystick.gameObject.SetActive(true);
        if (target != null)
        {
            if (PlayerPrefs.GetInt("TwoPlayers") == 1)
            {
                target = players[Random.Range(0, 2)];
            }
        }
        if(random)
        {
            GameObject posControl = new GameObject("PosRandom");
            posControl.transform.position = new Vector2(Random.Range(-140f, 140f), Random.Range(-70f, 70f));
            target = posControl.transform;
            Invoke(nameof(RandomPos), Random.Range(0f, 10f));
        }
        if (auto && randomSpawn == false)
        {
            Vector3 difference = target.position - transform.position;
            rotateZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg + offset;
            transform.rotation = Quaternion.Euler(0, 0, rotateZ);
        }
        if(auto)
        {
            speedMove *= Random.Range(0.8f, 1.2f);
            speedRotate *= Random.Range(0.8f, 1.2f);
        }
        else
        {
            updateSpeed = PlayerPrefs.GetInt("Update2");
            updateRotate = PlayerPrefs.GetInt("Update3");
        }
        rb = GetComponent<Rigidbody2D>();
        rotateZ = transform.eulerAngles.z;
        rb.drag += updateSpeed / 20f;
    }
    void RandomPos()
    {
        target.position = new Vector2(Random.Range(-140f, 140f), Random.Range(-70f, 70f));
        Invoke(nameof(RandomPos), Random.Range(0f, 10f));
    }
    private void OnEnable()
    {
        if (auto == false || randomSpawn) transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
    }
    void Update()
    {
        if ((Input.GetKey(KeyCode.UpArrow)&&(player == 0 || player == 2) || Input.GetKey(KeyCode.W) && (player == 0 || player == 1)) && auto == false || auto && noRotate == false || joyBoost)
        {
            rb.AddForce(transform.up * (speedMove + updateSpeed*4) * Time.deltaTime, ForceMode2D.Impulse);
            if (timeffect < 0)
            {
                Instantiate(effect, transform.position, transform.rotation);
                timeffect = 0.07f;
            }
            timeffect-=Time.deltaTime;
        }
        if ((Input.GetKey(KeyCode.RightArrow) && (player == 0 || player == 2) || Input.GetKey(KeyCode.D) && (player == 0 || player == 1)) && auto == false)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z - (speedRotate + updateRotate * 8) * Time.deltaTime);
        }
        if ((Input.GetKey(KeyCode.LeftArrow) && (player == 0 || player == 2) || Input.GetKey(KeyCode.A) && (player == 0 || player == 1)) && auto == false)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + (speedRotate + updateRotate * 8) * Time.deltaTime);
        }
        if (auto && noRotate == false)
        {
            Vector3 difference = target.position - transform.position;
            rotateZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg + offset;
            rotate = Mathf.MoveTowardsAngle(transform.eulerAngles.z, rotateZ, speedRotate * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, rotate);
        }
        if (target != null && PlayerPrefs.GetInt("TwoPlayers") == 1 && target.gameObject.activeInHierarchy == false)
        {
            if (players[0].gameObject.activeInHierarchy) target = players[0];
            if (players[1].gameObject.activeInHierarchy) target = players[1];
        }
        if(joy)
        {
            rotateZ = Mathf.Atan2(joystick.Vertical, joystick.Horizontal) * Mathf.Rad2Deg + offset;
            rotate = Mathf.MoveTowardsAngle(transform.eulerAngles.z, rotateZ, speedRotate * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, rotate);
            if (joystick.Direction.sqrMagnitude >= 0.9f) joyBoost = true;
            else joyBoost = false;
        }
        else if(joystick) joyBoost = false;
    }
    private void OnDisable()
    {
        if (random)
        {
            CancelInvoke();
            //Destroy(target.gameObject);
        }
    }
}
