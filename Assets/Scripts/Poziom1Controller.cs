using UnityEngine;

public class Poziom1Controller : MonoBehaviour
{
    public GameObject killwall;
    public float killwall_speed = 1f;
    public GameObject player;
    public Camera camera;
    public GameObject UI_base;
    enum Faza_poziomu { Przed_domem, Bieg_do_autobusu, na_przystanku}
    Faza_poziomu faza;

    float current_time;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_time = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - current_time > 5 && faza == Faza_poziomu.Przed_domem)
        {
            Player plrScript = player.GetComponent<Player>();
            plrScript.is_frozen = false;
            current_time = Time.time;
            faza = Faza_poziomu.Bieg_do_autobusu;
        }

        if (faza == Faza_poziomu.Bieg_do_autobusu)
        {
            killwall.transform.position += new Vector3(killwall_speed, 0f, 0f) * Time.deltaTime;
            camera.transform.position += new Vector3(killwall_speed, 0f, 0f) * Time.deltaTime;
        }
    }
}
