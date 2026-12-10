using UnityEngine;

public class killwall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject maybePlayer = collision.gameObject;
        GraczStaty staty = maybePlayer.GetComponent<GraczStaty>();
        Debug.Log(staty);
        if (staty != null)
        {
            staty.Stres = 101f;
        }
    }

}
