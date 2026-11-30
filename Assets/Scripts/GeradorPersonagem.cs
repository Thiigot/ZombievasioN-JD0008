using UnityEngine;

public class GeradorPersonagem : MonoBehaviour
{
    public GameObject[] personagens;

    void Awake()
    {
        int escolhido = PlayerPrefs.GetInt(
            "PersonagemSelecionado", 0
        );

        if (escolhido >= 0 && escolhido < personagens.Length)
        {
            Instantiate(
                personagens[escolhido],
                transform.position,
                transform.rotation
            );
        }
    }
}
