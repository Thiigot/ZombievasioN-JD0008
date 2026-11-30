using UnityEngine;
using UnityEngine.UI;
public class IconePersonagem : MonoBehaviour
{
    public Image icone;
    public Sprite[] retratos;

    void Start()
    {
        int escolhido = PlayerPrefs.GetInt("PersonagemSelecionado", 0);

        if (icone != null && escolhido >= 0 && escolhido < retratos.Length)
        {
            icone.sprite = retratos[escolhido];
        }
    }
}