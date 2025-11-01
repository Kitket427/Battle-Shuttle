using UnityEngine;
public class Soundtracks : MonoBehaviour
{
    [SerializeField] private AudioSource[] osts;
    private int number, next;
    private void Start()
    {
        number = Random.Range(0, osts.Length);
        next = number;
        Ready();
    }
    private void Update()
    {
        if (osts[number].isPlaying == false || Input.GetKeyDown(KeyCode.M))
        {
            osts[number].Stop();
            while(next == number)
            {
                next = Random.Range(0, osts.Length);
            }
            number = next;
            Ready();
        }
    }
    void Ready()
    {
        osts[number].Play();
    }
}
