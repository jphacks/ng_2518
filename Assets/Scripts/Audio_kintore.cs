using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_kintore : MonoBehaviour
{
    public AudioClip sound1;
    public AudioClip sound2;
    public AudioClip sound3;
    public AudioClip sound4;
    public AudioClip sound5;
    public AudioClip sound6;

    AudioSource audioSource;
    private int count=0;
    private int lastCount=0;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        count = GameManager.Instance.SquatTempCount;
        if (count != lastCount)
        {
            int randomSound = Random.Range(1, 7);
            switch (randomSound)
            {
                case 1:
                    audioSource.PlayOneShot(sound1);
                    break;
                case 2:
                    audioSource.PlayOneShot(sound2);
                    break;
                case 3:
                    audioSource.PlayOneShot(sound3);
                    break;
                case 4:
                    audioSource.PlayOneShot(sound4);
                    break;
                case 5:
                    audioSource.PlayOneShot(sound5);
                    break;
                case 6:
                    audioSource.PlayOneShot(sound6);
                    break;
            }
            lastCount = count;
        }

    }
}
