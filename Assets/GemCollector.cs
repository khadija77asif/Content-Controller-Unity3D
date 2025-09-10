using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GemCollector : MonoBehaviour
{
    // Counters for each gem type
    public int engagementGems = 0;
    public int strategyGems = 0;
    public int consistencyGems = 0;

    // UI Texts for counts
    public Text eGemText;
    public Text sGemText;
    public Text cGemText;

    // Game Over Canvas
    public GameObject gameOverPanel;

    // Start Panel Canvas
    public GameObject startPanel;

    // Gem Count Panel
    public GameObject gemCountPanel;

    // Audio
    private AudioSource sfxSource;      // plays gem collection sounds
    private AudioSource musicSource;    // plays background music

    public AudioClip gemSound;          // assign in Inspector
    public AudioClip backgroundMusic;   // assign in Inspector

    private void Start()
    {
        // Find or create AudioSources automatically
        GameObject audioObj = new GameObject("SFX_Player");
        sfxSource = audioObj.AddComponent<AudioSource>();

        GameObject musicObj = new GameObject("MusicPlayer");
        musicSource = musicObj.AddComponent<AudioSource>();
        musicSource.loop = true;

        if (backgroundMusic != null)
            musicSource.clip = backgroundMusic;

        // Play background music
        musicSource.Play();

        // Show start panel and hide gem count panel
        if (startPanel != null)
            startPanel.SetActive(true);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (gemCountPanel != null)
            gemCountPanel.SetActive(false);

        // Pause game at start
        Time.timeScale = 0f;

        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool collected = false;

        if (other.CompareTag("EngagementGem"))
        {
            engagementGems++;
            collected = true;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("StrategyGem"))
        {
            strategyGems++;
            collected = true;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("ConsistencyGem"))
        {
            consistencyGems++;
            collected = true;
            Destroy(other.gameObject);
        }

        if (collected && gemSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(gemSound, 0.8f); // play pickup sound
        }

        UpdateUI();
        CheckGameEnd();
    }

    private void UpdateUI()
    {
        if (eGemText != null)
            eGemText.text = engagementGems.ToString();

        if (sGemText != null)
            sGemText.text = strategyGems.ToString();

        if (cGemText != null)
            cGemText.text = consistencyGems.ToString();
    }

    private void CheckGameEnd()
    {
        if (engagementGems >= 1 && strategyGems >= 1 && consistencyGems >= 1)
        {
            Debug.Log("All gems collected! Game Over!");
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            // Pause the game
            Time.timeScale = 0f;
        }
    }

    // Function to start the game from Start Button
    public void StartGame()
    {
        if (startPanel != null)
            startPanel.SetActive(false);

        if (gemCountPanel != null)
            gemCountPanel.SetActive(true);

        // Resume game
        Time.timeScale = 1f;
    }
}
