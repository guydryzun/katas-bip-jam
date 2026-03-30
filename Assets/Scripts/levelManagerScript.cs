using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class SerializableList
{
    public List<GameObject> innerList = new List<GameObject>();
}

public class levelManagerScript : MonoBehaviour
{
    private int currentLevel = 0;
    public List<SerializableList> levels = new List<SerializableList>();
    [SerializeField] public menuButtonsScript buttonManager;

    public void changeLevel (int newLevel)
    {
        foreach (GameObject obj in levels[currentLevel].innerList)
        {
            obj.SetActive(false);
            if (buttonManager.nonSettingsObjects.Contains(obj)) buttonManager.nonSettingsObjects.Remove(obj);
        }
        currentLevel = newLevel;
        foreach (GameObject obj in levels[currentLevel].innerList)
        {
            obj.SetActive(true);
            buttonManager.nonSettingsObjects.Add(obj);
        }
    }
}
