using UnityEngine;
using TMPro;

public class CanvasScript : MonoBehaviour
{
    public GameObject groundPrefab;     //prefab platoforme
    public TextMeshProUGUI scoreText;       //ui element za prikaz rezultata
    public int score = 0;           //trenutni rezultat

    void Start()
    {
        //spwan 3 platforme na razlicitim pozicijama
        Instantiate(groundPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        Instantiate(groundPrefab, new Vector3(-6.0f, 3.0f, 0), Quaternion.identity);
        Instantiate(groundPrefab, new Vector3(6.0f, -3.0f, 0), Quaternion.identity);
    }
    //funkcija za azuriranje rezulatata
    public void UpdateScore()
    {
        scoreText.text = score.ToString();
    }
}
