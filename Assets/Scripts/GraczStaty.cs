using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
public class GraczStaty : MonoBehaviour
{
    [SerializeField, Range(0f, 100f)]
    public float Energia;
    [SerializeField, Range(0f, 100f)]
    public float Stres;
    public TMP_Text energiatekst;
    public Image fillenergia;
    public Image fillstres;
    public GameObject smierc_menu_prefab;
    bool isDead = false;

    // Update is called once per frame
    void Update()
    {
        energiatekst.SetText(Mathf.Floor(Energia)+ "/100");
        fillenergia.fillAmount = Energia / 100;
        fillstres.fillAmount = Stres / 100;

        if (Stres >= 100 && !isDead)
        {
            Instantiate(smierc_menu_prefab);
            isDead = true;
            gameObject.GetComponent<Player>().is_frozen = true;
        }
    }
}
