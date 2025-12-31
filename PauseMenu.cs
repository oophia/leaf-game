using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject canvasUI;
    public GameObject inventoryPanel;

    public GameObject mailPanel;

    public Transform homeSpawnPoint;  // Drag your HomeSpawnPoint into this in the Inspector

    //COMMENTED OUT
   // public PlayerLife life;
    //public GameObject movementCanvas;

    //// Sound toggles
    //public Toggle musicToggle;
    //public Toggle soundEffectsToggle;

    private void Start()
    {
        // Initialize the toggle states based on AudioManager values
        //musicToggle.isOn = AudioManager.instance.isMusicEnabled;
        //soundEffectsToggle.isOn = AudioManager.instance.areSoundEffectsEnabled;
    }

    private void Update()
    {
        // PC input for pausing with the Escape key
#if UNITY_STANDALONE || UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
#endif
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        canvasUI.SetActive(true);
        //movementCanvas.SetActive(false); // Disable movement UI
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        canvasUI.SetActive(false);
        //movementCanvas.SetActive(true); // Enable movement UI
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelMenuScene");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

     public void OpenInventory()
    {
        inventoryPanel.SetActive(true); // Show inventory UI
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false); // Hide inventory UI
    }


    public void OpenMail()
    {
        mailPanel.SetActive(true);
    }

    public void CloseMail()
    {
        mailPanel.SetActive(false);
    }

    public void GoHome()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && homeSpawnPoint != null)
        {
            player.transform.position = homeSpawnPoint.position;
            Debug.Log("Player teleported to Home.");
        }
        else
        {
            Debug.LogWarning("Player or Home Spawn Point not assigned!");
        }
    }



    //public void OnMusicToggle()
    //{
    //    AudioManager.instance.ToggleMusic(musicToggle.isOn);
    //}

    //public void OnSoundEffectsToggle()
    //{
    //    AudioManager.instance.ToggleSoundEffects(soundEffectsToggle.isOn);
    //}
}
