using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstructionManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject RawImage1;
    [SerializeField] private GameObject RawImage2;
    void Start()
    {
        RawImage1.SetActive(true);
        RawImage2.SetActive(false);
        StartCoroutine(ShowInstructions());
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private IEnumerator ShowInstructions()
    {
        yield return new WaitForSeconds(2.0f);
        RawImage1.SetActive(false);
        RawImage2.SetActive(true);
        yield return new WaitForSeconds(2.0f);
        RawImage2.SetActive(false);
        RawImage1.SetActive(true);
        yield return new WaitForSeconds(2.0f);
        RawImage1.SetActive(false);
        RawImage2.SetActive(true);
        yield return new WaitForSeconds(2.0f);
        RawImage2.SetActive(false);
        this.gameObject.SetActive(false);
    }
}
