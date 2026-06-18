using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    public void LoadScene(string Cena)
    {
        SceneManager.LoadScene(Cena);
    }

    public void Quit()
    {
        Application.Quit();
    }

}
