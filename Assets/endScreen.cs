using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class endScreen : MonoBehaviour
{
    [SerializeField] private string mainmenu = "MainMenu";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onStartGame()
    {
        SceneManager.LoadScene(mainmenu);
    }
}
