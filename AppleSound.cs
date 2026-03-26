using UnityEngine;

public class AppleSound : MonoBehaviour
{
    public AudioClip appleSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(appleSound, transform.position);
        Destroy(gameObject);      
            
    }
}
