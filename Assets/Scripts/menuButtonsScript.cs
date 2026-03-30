using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menuButtonsScript : MonoBehaviour
{
    private soundManager soundManager;
    [SerializeField] public List<GameObject> settingsObjects, nonSettingsObjects;
    private double x, y;
    [SerializeField] private GameObject camera_;

    private void Start()
    {
        soundManager = GameObject.FindGameObjectWithTag("soundManager").GetComponent<soundManager>();
        settingsObjects[1].GetComponent<Slider>().value = (float)soundManager.musicVolume;
        settingsObjects[3].GetComponent<Slider>().value = (float)soundManager.sfxVolume;
    }

    public void play()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        soundManager.playSfxClip(0);
        soundManager.wind.mute = true;
    }

    public void openSettings ()
    {
        foreach (GameObject obj in settingsObjects) obj.SetActive(true);
        foreach (GameObject obj in nonSettingsObjects) obj.SetActive(false);
        soundManager.playSfxClip(0);
    }

    public void openSettingsTwo()
    {
        foreach (GameObject obj in settingsObjects) obj.SetActive(true);
        foreach (GameObject obj in nonSettingsObjects) obj.SetActive(false);
        soundManager.playSfxClip(0);
        x = camera_.transform.position.x;
        y = camera_.transform.position.y;
        camera_.transform.position = new Vector3(0, 0, camera_.transform.position.z);
    }

    public void closeSettings()
    {
        foreach (GameObject obj in settingsObjects) obj.SetActive(false);
        foreach (GameObject obj in nonSettingsObjects) obj.SetActive(true);
        soundManager.playSfxClip(0);
    }

    public void closeSettingsTwo()
    {
        foreach (GameObject obj in settingsObjects) obj.SetActive(false);
        foreach (GameObject obj in nonSettingsObjects) obj.SetActive(true);
        soundManager.playSfxClip(0);
        camera_.transform.position = new Vector3((float)x, (float)y, camera_.transform.position.z);
    }

    public void changeSfxVolume(float newVolume)
    {
        soundManager.sfx.volume = newVolume;
        soundManager.voice.volume = newVolume;
        soundManager.sfxVolume = newVolume;
    }

    public void changeMusicVolume(float newVolume)
    {
        soundManager.main.volume = newVolume;
        soundManager.wind.volume = newVolume;
        soundManager.musicVolume = newVolume;
    }
}
