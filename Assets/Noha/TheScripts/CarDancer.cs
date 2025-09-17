
using UnityEngine;

public class CarDancer : MonoBehaviour
{
    Animator anim;


    void Awake()
    {
        anim = GetComponent<Animator>();
    }


    private void Start()
    {
        int randomDance = Random.Range(0, 3);
        anim.SetInteger("Dance", randomDance); // triggers the correct dance
        anim.speed = Random.Range(0.8f, 1.2f);
    }

}
