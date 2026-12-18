using UnityEngine;
using UnityEngine.SceneManagement;

public class Reiniciar : MonoBehaviour
{
    //Función para ir a la escena de gameplay
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
