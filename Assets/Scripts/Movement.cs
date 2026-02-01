using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    Rigidbody rb;
    [SerializeField] int upStrength = 25;
    [SerializeField] int rotateStrength = 0;
    AudioSource booster;
    [SerializeField] AudioClip engine;
    [SerializeField] ParticleSystem boosterParticle;
    [SerializeField] ParticleSystem leftThrustParticle;
    [SerializeField] ParticleSystem rightThrustParticle;
    

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        booster = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * upStrength * Time.fixedDeltaTime * 500);
            boosterParticle.Play();

            SoundIsPlaying(booster);
        }
        else
        {
            booster.Stop();
            boosterParticle.Stop();
        }
    }
    private void ProcessRotation()
    {
        float rotateVal = rotation.ReadValue<float>();
        rb.freezeRotation = true;

        if (rotation.IsPressed())
        {
            if (rotateVal < 0)
            {
                transform.Rotate(Vector3.forward * rotateStrength * Time.fixedDeltaTime);
                rightThrustParticle.Play();
            }
            else if (rotateVal > 0)
            {
                transform.Rotate(Vector3.back * rotateStrength * Time.fixedDeltaTime);
                leftThrustParticle.Play();
            }
        }
        else
        {
            rightThrustParticle.Stop();
            leftThrustParticle.Stop();
        }


        rb.freezeRotation = false;

    }
    private void SoundIsPlaying(AudioSource audioSource)
    {
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(engine);
        }
    }

}
