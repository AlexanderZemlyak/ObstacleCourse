using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class SettingsMenuController : MonoBehaviour
{
    public Transform xrOrigin;

    public Transform startPoint;

    public ContinuousMoveProvider continuousMoveProvider;

    public GrabMoveProvider[] grabMoveProviders;

    public TwoHandedGrabMoveProvider twoHandedGrabMoveProvider;

    public MusicController music;

    public Canvas canvas;

    private bool primaryPressed = false;

    public Slider moveSpeedSlider;
    public Slider musicVolumeSlider;
    public Button resetTimerButton;
    public Button restartLevelButton;
    public Button quitButton;

    void Start()
    {
        if (music == null)
            music = FindFirstObjectByType<MusicController>();

        if (moveSpeedSlider != null)
        {
            if (continuousMoveProvider != null)
                moveSpeedSlider.value = continuousMoveProvider.moveSpeed;

            moveSpeedSlider.onValueChanged.AddListener(OnMoveSpeedChanged);
            OnMoveSpeedChanged(moveSpeedSlider.value);
        }

        if (musicVolumeSlider != null)
        {
            if (music != null)
                musicVolumeSlider.value = music.Volume;

            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            OnMusicVolumeChanged(musicVolumeSlider.value);
        }

        if (resetTimerButton != null)
            resetTimerButton.onClick.AddListener(ResetTimer);

        if (restartLevelButton != null)
            restartLevelButton.onClick.AddListener(RestartLevel);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    private void Update()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        
        if (!device.isValid)
            return;

        if (device.TryGetFeatureValue(CommonUsages.primaryButton, out bool pressed))
        {
            if (pressed && !primaryPressed)
            {
                canvas.enabled = !canvas.enabled;
            }
            primaryPressed = pressed;
        }
    }

    public void OnMoveSpeedChanged(float value)
    {
        if (continuousMoveProvider != null)
            continuousMoveProvider.moveSpeed = value;

        if (grabMoveProviders != null)
        {
            foreach (GrabMoveProvider provider in grabMoveProviders)
            {
                if (provider != null)
                    provider.moveFactor = value;
            }
        }

        if (twoHandedGrabMoveProvider != null)
            twoHandedGrabMoveProvider.moveFactor = value;
    }

    public void OnMusicVolumeChanged(float value)
    {
        if (music != null)
            music.SetVolume(value);
    }

    public void ResetTimer()
    {
        if (RaceTimer.Instance != null)
            RaceTimer.Instance.ResetRace();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
