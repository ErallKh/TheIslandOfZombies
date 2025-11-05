using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Vector3 enemyScaleLeft;
    [SerializeField] private Vector3 enemyScaleRight;
    
    private Transform player;
    private bool canMove = true;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate()
    {
        if (canMove && player != null)
        {
            ChoosePlayer();
        }
    }

    private void ChoosePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        if (direction.x > 0)
            transform.localScale = enemyScaleLeft; 
        else if (direction.x < 0)
            transform.localScale = enemyScaleRight;
    }
    public void SetMovement(bool enabled)
    {
        canMove = enabled;
    }

    /*public float GetMoveSpeed()
    {
        return moveSpeed;
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }*/
}