using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5f;     // Velocidade
    private Vector2 movement;    // Guarda movimento em X e Y

    void Update()
    {
        // Lê o input do jogador
        float inputX = Input.GetAxisRaw("Horizontal"); // A/D ou ← →
        float inputY = Input.GetAxisRaw("Vertical");   // W/S ou ↑ ↓

        // Calcula movimento em ambos os eixos
        movement.x = inputX * speed * Time.deltaTime;
        movement.y = inputY * speed * Time.deltaTime;

        // Aplica movimento no objeto
        transform.Translate(movement);
    }
}
