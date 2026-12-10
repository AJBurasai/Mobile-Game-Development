using UnityEngine;
using System.Collections;

public class PotionIconBehaviour : MonoBehaviour
{
    /* This script handles the behaviour and movement of the
     * randomly spawning potion icons */

    private float riseSpeed = 0.5f;
    private float fadeDuration = 2f;
    private float lifespan = 2.5f;

    private SpriteRenderer sr;
    private float timer;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Destroy(this.gameObject, lifespan);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime, Space.World);
        Color colour = sr.color;
        colour.a = Mathf.Lerp(1f, 0f, timer / fadeDuration);
        sr.color = colour;
    }
}
