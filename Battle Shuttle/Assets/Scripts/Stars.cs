using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stars : MonoBehaviour
{
    private float rotate, rotateZ;
    void Start()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0,360));
        Rotate();
    }
    private void Update()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + Time.deltaTime * rotate);
        if (rotate > rotateZ + 0.1f) rotate -= Time.deltaTime;
        if(rotate < rotateZ - 0.1f) rotate += Time.deltaTime;
    }
    void Rotate()
    {
        rotateZ = Random.Range(-7f, 7f);
        Invoke(nameof(Rotate), Random.Range(0f, 60f));
    }
}
