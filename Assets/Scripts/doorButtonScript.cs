using UnityEngine;

public class doorButtonScript : MonoBehaviour
{
    [SerializeField] doorButtonScript[] buttons;
    [SerializeField] GameObject[] answerLights;
    public string answer;
    [SerializeField] private string value;
    [SerializeField] private int currentWord = 1;
    private Color green = new Color(0.02352941f, 0.454902f, 0.1607843f), yellow = new Color(1, 0.8627451f, 0.2901961f), orange = new Color(1, 0.5294118f, 0.1254902f), grey = new Color(0.9058824f, 0.9058824f, 0.9058824f), black = new Color(0.1019608f, 0.1019608f, 0.1019608f);
    [SerializeField] private GameObject[] objectsDis;
    [SerializeField] private GameObject[] objectsAct;
    private soundManager soundManager;

    private void Start()
    {
        soundManager = GameObject.FindGameObjectWithTag("soundManager").GetComponent<soundManager>();
    }

    private void OnMouseDown()
    {
        if (currentWord == 1 && GetComponent<SpriteRenderer>().color == grey)
        {
            soundManager.playSfxClip(0);
            GetComponent<SpriteRenderer>().color = green;
            answer += value;
            if (!answer.Equals("GET"))
            {
                foreach (doorButtonScript buttonScript in buttons) buttonScript.answer = answer;
                if (answer.Length >= 3)
                {
                    foreach (doorButtonScript buttonScript in buttons)
                    {
                        buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                        buttonScript.answer = "";
                    }
                }
            }
            else
            {
                answerLights[currentWord - 1].GetComponent<SpriteRenderer>().color = green;
                foreach (doorButtonScript buttonScript in buttons)
                {
                    buttonScript.currentWord++;
                    buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                    buttonScript.answer = "";
                }
            }
        }
        else if (currentWord == 2 && GetComponent<SpriteRenderer>().color == grey)
        {
            soundManager.playSfxClip(0);
            GetComponent<SpriteRenderer>().color = yellow;
            answer += value;
            if (!answer.Equals("OUT"))
            {
                foreach (doorButtonScript buttonScript in buttons) buttonScript.answer = answer;
                if (answer.Length >= 3)
                {
                    foreach (doorButtonScript buttonScript in buttons)
                    {
                        buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                        buttonScript.answer = "";
                    }
                }
            }
            else
            {
                answerLights[currentWord - 1].GetComponent<SpriteRenderer>().color = yellow;
                foreach (doorButtonScript buttonScript in buttons)
                {
                    buttonScript.currentWord++;
                    buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                    buttonScript.answer = "";
                }
            }
        }
        else if (currentWord == 3 && GetComponent<SpriteRenderer>().color == grey)
        {
            GetComponent<SpriteRenderer>().color = orange;
            answer += value;
            if (!answer.Equals("NOW"))
            {
                soundManager.playSfxClip(0);
                foreach (doorButtonScript buttonScript in buttons) buttonScript.answer = answer;
                if (answer.Length >= 3)
                {
                    foreach (doorButtonScript buttonScript in buttons)
                    {
                        buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                        buttonScript.answer = "";
                    }
                }
            }
            else
            {
                soundManager.playSfxClip(1);
                answerLights[currentWord - 1].GetComponent<SpriteRenderer>().color = orange;
                foreach (doorButtonScript buttonScript in buttons)
                {
                    buttonScript.currentWord++;
                    buttonScript.gameObject.GetComponent<SpriteRenderer>().color = grey;
                    buttonScript.answer = "";
                }
                foreach (GameObject obj in objectsDis) obj.SetActive(false);
                foreach (GameObject obj in objectsAct) obj.SetActive(true);
            }
        }
        else if (currentWord == 12 && GetComponent<SpriteRenderer>().color == black)
        {
            GetComponent<SpriteRenderer>().color = grey;
            answer += value;
            if (!answer.Equals("KEY"))
            {
                soundManager.playSfxClip(0);
                foreach (doorButtonScript buttonScript in buttons) buttonScript.answer = answer;
                if (answer.Length >= 3)
                {
                    foreach (doorButtonScript buttonScript in buttons)
                    {
                        buttonScript.gameObject.GetComponent<SpriteRenderer>().color = black;
                        buttonScript.answer = "";
                    }
                }
            }
            else
            {
                soundManager.playSfxClip(1);
                foreach (doorButtonScript buttonScript in buttons)
                {
                    buttonScript.currentWord += 10;
                    buttonScript.gameObject.GetComponent<SpriteRenderer>().color = black;
                    buttonScript.answer = "";
                }
                foreach (GameObject obj in objectsDis) obj.SetActive(false);
                foreach (GameObject obj in objectsAct) obj.SetActive(true);
            }
        }
    }
}
