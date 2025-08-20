using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float speed = 3f;   // Velocidade do inimigo
    private Transform player;  // Referência ao player

    void Start()
    {
        // Procura o objeto chamado "candence" na cena
        GameObject playerObj = GameObject.Find("Candence");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player 'candence' não encontrado!");
        }
    }

    void Update()
    {
        if (player == null) return;

        // Direção do inimigo até o player
        Vector2 direction = player.position - transform.position;
        direction.Normalize(); // deixa a direção com tamanho 1

        // Movimento do inimigo
        Vector2 movement = direction * speed * Time.deltaTime;

        transform.Translate(movement);
    }
}