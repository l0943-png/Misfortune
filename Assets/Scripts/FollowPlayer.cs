using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    public GameObject target;
    public float stop_range = 2f;
    public float minimum_range = 8f;
    public float maximum_range = 10f;
    public float speed = 2000f;
    public float attackCooldownTime = 1f;
    public float attack_damage = 5f;
    public float floor_range = 1f;
    float timeOdAttack = 0f;
    Rigidbody2D rigidbody;
    enum State {Idle, Chase, Attack};
    State current_state = State.Idle;

    GraczStaty graczStaty;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.freezeRotation = true;
        graczStaty = target.GetComponent<GraczStaty>();
    }

    // Update is called once per frame
    private void Update()
    {
        float dist = Mathf.Abs(Mathf.Sqrt(Mathf.Pow(target.transform.position.x - transform.position.x,2)+ Mathf.Pow(target.transform.position.y - transform.position.y, 2)));
        if (dist < stop_range)
        {
            current_state = State.Attack;
        }
        else
        {
            if (dist < minimum_range)
            {
                current_state = State.Chase;
            }
            else
            {
                if (dist > maximum_range)
                {
                    current_state = State.Idle;
                }
            }
        }
        timeOdAttack += Time.deltaTime;
        if (current_state == State.Chase)
        {
            Vector3 target_pos = new Vector2(target.transform.position.x, 0);
            Vector3 new_self_pos = new Vector2(transform.position.x, 0);
            Vector3 move = (target_pos - new_self_pos).normalized;
            Debug.Log("COT US SIEDAZIEJE, ZNAK"+Mathf.Sign(move.x)+"     DELTA:" +Time.deltaTime+"PREDKOSC CZY COS"+ speed);
            Debug.Log(Mathf.Sign(move.x) * Time.deltaTime * speed);
            rigidbody.linearVelocityX=(Mathf.Sign(move.x) * Time.deltaTime * speed); //+= move * Time.deltaTime * speed;
        }
        if (current_state == State.Attack && timeOdAttack > attackCooldownTime)
        {
            timeOdAttack = 0;
            graczStaty.Stres += attack_damage;

        }
    }

    void FixedUpdate()
    {
        
    }
}
