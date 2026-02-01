using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ObjectHit : MonoBehaviour
{
    [SerializeField] int sec = 0;
    [SerializeField] AudioClip crash;
    [SerializeField] AudioClip success;
    [SerializeField] ParticleSystem successParticle;
    [SerializeField] ParticleSystem crashParticle;

    AudioSource mySound;

    bool isControllable = true;
    bool iscollidable = true;
    bool iscrashed = false;
    private void Start()
    {
        mySound = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame == true)
        {
            iscollidable = !iscollidable;
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !iscollidable) return;

        if (collision.gameObject.tag == "Object")
        {
            AfterCrash();
        }
        else if (collision.gameObject.tag == "End")
        {
            AfterSuccess();
        }
    }
    void AfterCrash()
    {
        isControllable = false;
        mySound.Stop();
        mySound.PlayOneShot(crash);
        iscrashed = true;
        Invoke("LoadScene", sec);
        GetComponent<Movement>().enabled = false;
        crashParticle.Play();
    }
    void AfterSuccess()
    {
        isControllable = false;
        mySound.Stop();
        GetComponent<Movement>().enabled = false;
        iscrashed = false;
        Invoke("LoadScene", sec);
        mySound.PlayOneShot(success);
        successParticle.Play();
    }
    void LoadScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (iscrashed)
        {
            SceneManager.LoadScene(currentSceneIndex);
        }
        else
        {
            int nextSceneIndex = currentSceneIndex + 1;
            if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
            {
                nextSceneIndex = 1;
            }

            SceneManager.LoadScene(nextSceneIndex);
        }
    }

}
