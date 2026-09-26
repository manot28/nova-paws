using UnityEngine;

public class AnimEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private Animation clip;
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

    public void ClipPlay()
    {
        clip.Play();
    }

    public void  Disable()
    {
        gameObject.SetActive(false);
    }
    
}
