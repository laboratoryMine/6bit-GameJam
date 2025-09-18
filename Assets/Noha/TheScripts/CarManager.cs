using System.Collections;
using UnityEngine;



public class CarManager : MonoBehaviour
{
    public float minSpeed = 3f;
    public float maxSpeed = 6f;
    private float targetSpeed;     // the "desired" speed
    private float currentSpeed;    // what we actually apply
    public float acceleration = 4f;
    public float deceleration = 6f;



    bool initialized;

    Rigidbody rb;




     AudioSource carAudio;      
    public AudioClip[] beepClip;


  public  AudioClip[] musicClips;
    private AudioSource musicAudio;



    public float slowSpeedThreshold = 1f;
    public float hornCooldown = 2f;   // delay between honks
    public float hornRayLength = 6f;  // how far ahead to check for cars
    private float lastHornTime;

    public float stoppingDistance = 4f;
    private void Awake()
    {
        carAudio = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
   
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.freezeRotation = true;

        musicAudio = GetComponentInChildren<AudioSource>();
        musicAudio.loop = true;
    }

    private void Start()
    {

        if (musicClips.Length > 0)
        {
            musicAudio.pitch = Random.Range(0.95f, 1.05f);
            musicAudio.volume = Random.Range(0.8f, 1f);

            musicAudio.clip = musicClips[Random.Range(0, musicClips.Length)];
            musicAudio.Play();
        }
    }
    public void Initialized()
    {
        targetSpeed = Random.Range(minSpeed, maxSpeed);
        currentSpeed = targetSpeed;

        initialized = true;
    


        if (carAudio) carAudio.pitch = Random.Range(0.9f, 1.1f);
    }


    private void FixedUpdate()
    {
        if (!initialized) return;

        bool blocked = IsBlocked();
        if (blocked)
        {
            // slow down smoothly to 0
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.fixedDeltaTime);

            // honk if cooldown ready
            if (Time.time > lastHornTime + hornCooldown)
            {
                Honk();
                lastHornTime = Time.time;
            }
        }
        else
        {
            // accelerate back to target speed
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);
        }

        rb.linearVelocity = transform.forward * currentSpeed;

        if (transform.position.z > 50f)
        {
            Destroy(gameObject);
        }
    }
        bool IsBlocked()
        {
            if(Physics.Raycast(transform.position,transform.forward, out RaycastHit 
                hit, hornRayLength))
            {
                if (hit.collider.CompareTag("Car")|| hit.collider.CompareTag("GreenCar"))
                {
                return  hit.distance <= stoppingDistance; 
                }
            }
        return false;
    }
    void Honk()
    {
        if (carAudio && hornRayLength > 0)
        {

            AudioClip clip = beepClip[Random.Range(0, beepClip.Length)];
            carAudio.pitch = Random.Range(0.95f, 1.1f);
            carAudio.volume = Random.Range(0.8f, 1f);
            carAudio.PlayOneShot(clip);
        }
        
        }

      
    }

