using UnityEngine;

using UnityEngine.SceneManagement;

public class MudarCena : MonoBehaviour
{
    public void CarregarCena(string nomeCena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCena);
    }
}
