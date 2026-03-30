using UnityEngine;

public class buttonScript : MonoBehaviour
{
    public int value;
    [SerializeField] private buttonScript[] buttons;
    [SerializeField] private GameObject leftSide, rightSide;
    private soundManager soundManager;

    private void Start()
    {
        soundManager = GameObject.FindGameObjectWithTag("soundManager").GetComponent<soundManager>();
    }

    private void OnMouseDown()
    {
        soundManager.playSfxClip(0);
        value = (value + 1) % 4;
        if (value == 0) GetComponent<SpriteRenderer>().color = Color.white;
        else if (value == 1) GetComponent<SpriteRenderer>().color = new Color(0.972549f, 0.2588235f, 0.2588235f);
        else if (value == 2) GetComponent<SpriteRenderer>().color = new Color(0.3960784f, 0.6156863f, 0.9490196f);
        else GetComponent<SpriteRenderer>().color = new Color(1, 0.8627451f, 0.2901961f);
        bool good = true;
        for (int i = 0; i <  buttons.Length; i++)
        {
            if ((i == 1 || i == 2 || i == 4 || i == 5) && buttons[i].value != 1) good = false;
            else if ((i == 10 || i == 11) && buttons[i].value != 2) good = false;
            else if ((i == 3 || i == 6 || i == 9) && buttons[i].value != 3) good = false;
            else if ((i == 0 || i == 7 || i == 8) && buttons[i].value != 0) good = false;
        }
        if (good)
        {
            leftSide.SetActive(true);
        }
        else
        {
            good = true;
            for (int i = 0; i < buttons.Length; i++)
            {
                if ((i == 3 || i == 6 || i == 9) && buttons[i].value != 1) good = false;
                else if ((i == 4 || i == 5) && buttons[i].value != 2) good = false;
                else if ((i == 0 || i == 1) && buttons[i].value != 3) good = false;
                else if ((i == 2 || i == 7 || i == 8 || i == 10 || i == 11) && buttons[i].value != 0) good = false;
            }
            if (good)
            {
                rightSide.SetActive(true);
            }
        }
    }
}
