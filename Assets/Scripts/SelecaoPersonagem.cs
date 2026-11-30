using UnityEngine;
using UnityEngine.SceneManagement;

public class SelecaoPersonagem : MonoBehaviour
{
    public void Selecionar(int personagem)
    {
        PlayerPrefs.SetInt("PersonagemSelecionado", personagem);
        PlayerPrefs.Save();
        Debug.Log("Personagem escolhido: " + personagem);
        SceneManager.LoadScene("MainScene");
    }
}
