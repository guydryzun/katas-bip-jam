using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class cutsceneScript : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    private int currentVisibleCharIndex;
    private Coroutine typeWriterCoroutine_;
    private int currentText = 0;
    [SerializeField] private string[] texts;
    [SerializeField] private GameObject[] buttons;
    [SerializeField] GameObject camera_, levelManager;
    private soundManager soundManager;

    private void Start()
    {
        soundManager = GameObject.FindGameObjectWithTag("soundManager").GetComponent<soundManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (currentVisibleCharIndex < text.textInfo.characterCount + 1 && typeWriterCoroutine_ != null)
            {
                text.maxVisibleCharacters = text.text.Length;
                currentVisibleCharIndex = text.text.Length;
            }
            else if (texts.Length > currentText)
            {
                changeText(texts[currentText]);
                if (currentText == 5) foreach (GameObject obj in buttons) obj.SetActive(true);
                else if (currentText == 6) foreach (GameObject obj in buttons) obj.SetActive(false);
                currentText++;
            }
            else
            {
                text.maxVisibleCharacters = 1000;
                camera_.transform.position = new Vector3(18.5f, 0, camera_.transform.position.z);
                soundManager.playMusicClip(1);
                levelManager.GetComponent<levelManagerScript>().changeLevel(1);
            }
        }
    }

    private IEnumerator typeWriter()
    {
        TMP_TextInfo textinfo = text.textInfo;
        while (currentVisibleCharIndex < textinfo.characterCount + 1)
        {
            yield return new WaitForSeconds(1 / 30f);
            text.maxVisibleCharacters++;
            currentVisibleCharIndex++;
        }
        soundManager.playMusicClip(0);
    }

    private void changeText(string newText)
    {
        if (typeWriterCoroutine_ != null)
        {
            StopCoroutine(typeWriterCoroutine_);
        }
        text.text = newText;
        text.maxVisibleCharacters = 0;
        currentVisibleCharIndex = 0;
        typeWriterCoroutine_ = StartCoroutine(typeWriter());
        soundManager.playMusicClip(0);
    }
}
