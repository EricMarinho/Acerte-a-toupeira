using System;
using UnityEngine;
using UnityEngine.UI;

public class ToupeiraHandler : MonoBehaviour
{
    private float hideTime = 1.5f;
    private float hideTimer = 0f;
    private bool isActive = false;

    private Button toupeiraButton;
    private Image toupeiraImage;

    [HideInInspector] public int index;

    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        toupeiraButton = GetComponent<Button>();
        toupeiraImage = GetComponent<Image>();

        toupeiraButton.onClick.AddListener(OnToupeiraClicked);
    }

    private void OnToupeiraClicked()
    {
        if (!isActive) return;
        isActive = false;
        toupeiraImage.enabled = false;

        gameManager.OnToupeiraScored?.Invoke(index);
    }

    private void Update()
    {
        if (!isActive) return;
        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0f)
        {
            HideToupeira();
        }
    }
    public void StartHideTimer()
    {
        isActive = true;
        hideTimer = hideTime;
    }
    private void HideToupeira()
    {
        isActive = false;
        toupeiraImage.enabled = false;
        // Notify GameManager that the toupeira was missed
        gameManager.OnToupeiraMissed?.Invoke();
    }
}
