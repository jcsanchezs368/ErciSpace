using UnityEngine;
using System.Collections;

public class Tentaculo : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;

    public AudioClip sonidoAtaque;
    public GameObject hitbox;

    public float cooldown = 20f;
    public float duracionAtaque = 1f;

    private float tiempoSiguienteAtaque;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        hitbox.SetActive(false);

        tiempoSiguienteAtaque = Time.time + cooldown;
    }

    void Update()
    {
        if (Time.time >= tiempoSiguienteAtaque)
        {
            animator.SetTrigger("Attack");

            tiempoSiguienteAtaque = Time.time + cooldown;
        }
    }


    public void ActivarHitbox()
    {
        hitbox.SetActive(true);
    }

    public void DesactivarHitbox()
    {
        hitbox.SetActive(false);
    }


    public void ReproducirSonidoAtaque()
    {
        audioSource.PlayOneShot(sonidoAtaque);
    }
}