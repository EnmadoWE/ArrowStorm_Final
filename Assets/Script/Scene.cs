using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public AudioClip buttonClickSound;

    public void Play()
    {
        StartCoroutine(PlaySoundAndLoadScene(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public void OnButtonClick()
    {
        StartCoroutine(PlaySoundAndLoadScene("GamePlay"));
    }

    IEnumerator PlaySoundAndLoadScene(object sceneTarget)
    {
        if (buttonClickSound != null)
        {
            AudioSource.PlayClipAtPoint(buttonClickSound, Camera.main.transform.position);
        }

        yield return new WaitForSeconds(0.15f);

        if (sceneTarget is string)
        {
            SceneManager.LoadScene((string)sceneTarget);
        }
        else if (sceneTarget is int)
        {
            SceneManager.LoadScene((int)sceneTarget);
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GamePlay");
    }
}