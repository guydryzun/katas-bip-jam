using DG.Tweening;
using System.Collections;
using UnityEngine;

public class transitionScript : MonoBehaviour
{
    [SerializeField] float camX, camY;
    [SerializeField] GameObject camera_, levelManager;
    [SerializeField] int newLevel;
    private void OnMouseDown()
    {
        camera_.transform.position = new Vector3(camX, camY, camera_.transform.position.z);
        levelManager.GetComponent<levelManagerScript>().changeLevel(newLevel);
    }

    private IEnumerator transition ()
    {
        camera_.transform.Find("transition box").gameObject.SetActive(true);
        camera_.transform.Find("transition box").DOLocalMove(new Vector3(-27f, 0, 10), 1).SetEase(Ease.InOutCubic);
        yield return new WaitForSeconds(0.5f);
        camera_.transform.position = new Vector3(camX, camY, camera_.transform.position.z);
        yield return new WaitForSeconds(0.6f);
        camera_.transform.Find("transition box").gameObject.SetActive(false);
    }
}
