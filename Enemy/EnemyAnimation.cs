using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private Animator anim;
    
    private EnemyMovement enemyMovement;
    private EnemyCombat enemyCombat;
    private bool wasMoving = false;

    private void Start()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCombat = GetComponent<EnemyCombat>();
        
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    private void Update()
    {
        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        if (anim == null) return;

        bool isMoving = enemyMovement != null && enemyMovement.enabled;
        if (isMoving != wasMoving)
        {
            anim.SetBool("IsMoving", isMoving);
            wasMoving = isMoving;
        }

        if (enemyCombat != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, 
                GameObject.FindGameObjectWithTag("Player").transform.position);
            
            bool inAttackRange = distanceToPlayer <= enemyCombat.GetAttackRange();
            anim.SetBool("InAttackRange", inAttackRange);
        }
    }

    public void OnAttackAnimationEnd()
    {
        enemyMovement?.SetMovement(true);
    }
}