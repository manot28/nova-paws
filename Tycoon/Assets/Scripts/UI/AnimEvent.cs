using UnityEngine;

public class AnimEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private ParticleSystem ps;
    void Start()
    {
        ps = GetComponentInChildren<ParticleSystem>();    
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TriggerParticle()
    {
        ps.Play();
    }
}
