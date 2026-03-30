using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class computerCheck : MonoBehaviour
{
    [SerializeField] levelManagerScript levelManager;
    [SerializeField] GameObject camera_;
    private int letterCount = 0;
    private string answer = "";
    [SerializeField] TextMeshProUGUI letter1, letter2, letter3, endText;
    private List<TextMeshProUGUI> answerTexts;
    [SerializeField] private int view;
    [SerializeField] private GameObject[] objectsDis;
    [SerializeField] private GameObject[] objectsAct;
    private soundManager soundManager;

    private void Start()
    {
        if (answerTexts == null)
        {
            answerTexts = new List<TextMeshProUGUI> ();
            answerTexts.Add (letter1);
            answerTexts.Add (letter2);
            answerTexts.Add (letter3);
        }
        soundManager = GameObject.FindGameObjectWithTag("soundManager").GetComponent<soundManager>();
    }

    private void Update()
    {
        if (view == 1 && answer.Equals("clu"))
        {
            correctAnswer(1);
        }
        else if (view == 2 && answer.Equals("ltr"))
        {
            soundManager.playSfxClip(1);
            correctAnswer(2);
        }
        else if (view == 12 && answer.Equals("wav"))
        {
            correctAnswer(9);
        }
        else if (view == 3 && answer.Equals("box"))
        {
            camera_.transform.position = new Vector3(0, 0, camera_.transform.position.z);
            levelManager.changeLevel(0);
            endText.text = "you won\n tha nks for pla yin g\n mad eby vap or_ wav\n for the BIP jam";
        }
        if (letterCount < 3) for (int i = (int)KeyCode.A; i <= (int)KeyCode.Z; i++)
            {
                if (Input.GetKeyDown((KeyCode)i))
                {
                    answer += (char)i;
                    answerTexts[letterCount].text = "" + (char)(i - 32);
                    letterCount++;
                    if (letterCount == 1) soundManager.playSfxClip(2);
                    else if (letterCount == 2) soundManager.playSfxClip(3);
                    else soundManager.playSfxClip(4);
                    break;
                }
            }
        if (letterCount > 0 && Input.GetKeyDown(KeyCode.Backspace))
        {
            letterCount--;
            answer = answer.Substring(0, answer.Length - 1);
            answerTexts[letterCount].text = "_";
            soundManager.playSfxClip(5);
        }
    }

    private void correctAnswer(int level)
    {
        foreach (GameObject obj in objectsDis)
        {
            if (levelManager.levels[level].innerList.Contains(obj)) levelManager.levels[level].innerList.Remove(obj);
            if (levelManager.buttonManager.nonSettingsObjects.Contains(obj)) levelManager.buttonManager.nonSettingsObjects.Remove(obj);
            obj.SetActive(false);
        }
        foreach (GameObject obj in objectsAct)
        {
            levelManager.levels[level].innerList.Add(obj);
            levelManager.buttonManager.nonSettingsObjects.Add(obj);
            obj.SetActive(true);
        }
        gameObject.SetActive(false);
    }
}
