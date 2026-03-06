using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameControler : MonoBehaviour
{
    public GameObject gameOver;
    public GameObject gameWon;
    public TextMeshProUGUI texto;

    public Button buttonReplay1;
    public Button buttonReplay2;
    int puntos = 0;

    void Start()
    {
        buttonReplay1.onClick.AddListener(Reload);
        buttonReplay2.onClick.AddListener(Reload);
    }
    void Update()
    {

    }

    public void ObtenerPuntos(int cantidad)
    {
        puntos += cantidad;
        texto.text = "Puntos: " + puntos;
    }

    public void GameOver()
    {
        gameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameWon()
    {
        gameWon.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reload()
    {
        gameOver.SetActive(false);
        gameWon.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }
}
