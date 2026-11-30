using UnityEngine;

public class GeradorPersonagem : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Animator playerAnimator;

    [Header("Animator Controllers")]
    [SerializeField] private RuntimeAnimatorController[] personagens;

    void Awake()
    {
        int escolhido = PlayerPrefs.GetInt(
            "PersonagemSelecionado", 0
        );

        if (escolhido >= 0 && escolhido < personagens.Length)
        {
            playerAnimator.runtimeAnimatorController =
                personagens[escolhido];
        }
    }
}
