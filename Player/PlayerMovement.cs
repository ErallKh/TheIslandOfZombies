using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Animator anim;
    private float speed = 5.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Получаем значения с джойстика или клавиатуры
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Создаем вектор движения
        Vector2 movement = new Vector2(moveX, moveY);

        // Обновляем позицию
        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
        if(moveX != 0 || moveY != 0)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
        
        // Поворот персонажа
        if (movement != Vector2.zero)
        {
            // Определяем основное направление
            if (Mathf.Abs(moveX) > Mathf.Abs(moveY))
            {
                transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
            }
        }
    }
}
