using UnityEngine;

public class REDEBUL : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GraczStaty statyy;

    void Start()
    {
        statyy = GameObject.Find("Gracz").GetComponent<GraczStaty>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        // Check for specific tags or names
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("REDEBULL DODA CI SKRZYDELEKE");
            statyy.Stres += 10;
            statyy.Energia += 30;
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
