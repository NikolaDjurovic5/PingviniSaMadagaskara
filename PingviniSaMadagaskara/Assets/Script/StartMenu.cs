using UnityEngine;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    public GameObject startPanel;  //panel sa dugmemtom start

    void Start()
    {
        Time.timeScale = 0f;         //pauziram igru dok nije startovana
        startPanel.SetActive(true);     //prikazujem start panel da igrac sitsne start
    }

    public void OnStartButtonPressed()
    {
        startPanel.SetActive(false);    //sakrij start panel kad igrac stisne dugme start
        Time.timeScale = 1f;    //nastavljam igru
    }
}
