using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI SquatTempCountText;
    [SerializeField] private TextMeshProUGUI MoneyTempCountText;
    [SerializeField] private GameObject Panel1;
    [SerializeField] private GameObject Panel2;

    private int MoneyTempCount=0;

    // Start is called before the first frame update
    void Start()
    {
        Panel1.gameObject.SetActive(true);
        Panel2.gameObject.SetActive(false);
        MoneyTempCount = GameManager.Instance.SquatTempCount * GameManager.Instance.MoneyPerCount;
        GameManager.Instance.MoneyTempCount = MoneyTempCount;
        SquatTempCountText.text = $"{GameManager.Instance.SquatTempCount}";
        MoneyTempCountText.text = $"{GameManager.Instance.MoneyTempCount}円"; 
        GameManager.Instance.SquatTempCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextButtonOnClick()
    {
        Panel1.gameObject.SetActive(false);
        Panel2.gameObject.SetActive(true);
    }


}
