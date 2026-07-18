using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip seClip;
    public float moveDistance = 1f;
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    private bool isMoving = false;

    private int horizontalpo = 0;
    private int verticalpo = 0;
    public int size = 5;
    private float asize;

    // Start is called before the first frame update
    void Start()
    {
        asize = (size - 1) / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isMoving)
        {
            if (verticalpo < asize)
            {
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                {
                    StartCoroutine(Move(Vector3.forward));
                    verticalpo += 1;
                }
            }
            if (verticalpo > -asize)
            {
                if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                {
                    StartCoroutine(Move(Vector3.back));
                    verticalpo -= 1;
                }
            }
            if (horizontalpo < asize)
            {
                if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                {
                    StartCoroutine(Move(Vector3.right));
                    horizontalpo += 1;
                }
            }
            if (horizontalpo > -asize)
            {
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    StartCoroutine(Move(Vector3.left));
                    horizontalpo -= 1;
                }
            }
        }
    }

    IEnumerator Move(Vector3 direction)
    {
        isMoving = true;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + direction * moveDistance;

        float elapsedTime = 0f;
        float duration = moveDistance / moveSpeed;

        while (elapsedTime < moveDistance / moveSpeed)
        {
            float t = elapsedTime / duration;
            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t) + new Vector3(0, height, 0);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
        isMoving = false;
        StartCoroutine(PlaySound());
    }

    IEnumerator PlaySound()
    {
        audioSource.volume = 0.5f;
        audioSource.clip = seClip;
        audioSource.Play();
        float duration = 0.3f;
        float currentTime = 0f;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0.5f, 0f, currentTime / duration);
            yield return null;
        }
        audioSource.volume = 0f;
        audioSource.Stop();
    }
}
