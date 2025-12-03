using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private List<Image> toupeiras;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text lifesText;

    private float enableToupeiraTimeMin = 0.5f;
    private float enableToupeiraTimeMax = 2f;
    private float toupeiraTimer = 0f;
    private bool timerShouldRun = false;

    private int score = 0;
    private int lifes = 3;

    public Action OnToupeiraMissed;
    public Action<int> OnToupeiraScored;

    private void Start()
    {
        playButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
        int index = 0;
        foreach (var toupeira in toupeiras)
        {
            toupeira.GetComponent<ToupeiraHandler>().index = index;
        }
        UpdateUI();

        OnToupeiraMissed += LoseLife;
        OnToupeiraScored += OnToupeiraClicked;
    }

    private void OnDestroy()
    {
        playButton.onClick.RemoveListener(StartGame);
        quitButton.onClick.RemoveListener(QuitGame);
    }

    private void Update()
    {
        if (!timerShouldRun) return;
        toupeiraTimer -= Time.deltaTime;
        if (toupeiraTimer <= 0f)
        {
            EnableRandomToupeira();
            toupeiraTimer = UnityEngine.Random.Range(enableToupeiraTimeMin, enableToupeiraTimeMax);
        }
    }

    private void EnableRandomToupeira()
    {
        int index = UnityEngine.Random.Range(0, toupeiras.Count);
        Image toupeira = toupeiras[index];
        toupeira.enabled = true;
        toupeira.GetComponent<ToupeiraHandler>().StartHideTimer();
    }

    private void StartGame()
    {
        score = 0;
        lifes = 3;
        timerShouldRun = true;
        UpdateUI();
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void OnToupeiraClicked(int index)
    {
        score += 10;
        UpdateUI();
        toupeiras[index].enabled = false;
    }

    private void LoseLife()
    {
        lifes--;
        UpdateUI();
        if (lifes <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        timerShouldRun = false;
        foreach (var toupeira in toupeiras)
        {
            toupeira.enabled = false;
        }

        lifesText.SetText("Fim de Jogo!");
    }

    private void UpdateUI()
    {
        scoreText.text = "Pontuação: " + score;
        lifesText.text = "Vidas: " + lifes;
    }
}
