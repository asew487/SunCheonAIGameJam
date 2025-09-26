using System;
using UnityEngine;

public class Grabber : MonoBehaviour
{
    public Action<Prey> OnGrabbed;

    [SerializeField] private Beak leftBeak;
    [SerializeField] private Beak rightBeak;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Prey"))
        {
            Prey prey = collision.gameObject.GetComponent<Prey>();
            leftBeak.StartGrab();
            rightBeak.StartGrab();
            //OnGrabbed?.Invoke(prey);
        }
    }
}
