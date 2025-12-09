using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class CloudsMovement : MonoBehaviour
{
    ParticleSystem particleSys;
    ParticleSystem.Particle[] particles;

    [SerializeField, Range(0f, 0.5f)]
    float windSpeed = 0.2f;

    public Texture2D[] highWind;
    public Texture2D[] lowWind;

    [SerializeField] Texture2D[] clouds;

    float t = 0.0f;
    public int texIndex = 0;
    // Start is called before the first frame update
    void Start()
    {
        particleSys = GetComponent<ParticleSystem>();
        var shape = particleSys.shape;
        shape.texture = clouds[0];
    }

    // Update is called once per frame
    void Update()
    {
        if (particles == null || particles.Length < particleSys.main.maxParticles)
        {
            particles = new ParticleSystem.Particle[particleSys.main.maxParticles];
        }

        t += Time.deltaTime;
        if(t > 100.0f)
        {
            texIndex++;
            if(texIndex == clouds.Length)
            {
                texIndex = 0;
            }
            t = 0.0f;

            var shape = particleSys.shape;
            shape.texture = clouds[texIndex];
        }

        int numParticles = particleSys.GetParticles(particles);

        for (int i = 0; i < numParticles; i++)
        {
            Vector3 pos = particles[i].position;
            Vector3 n = pos.normalized;
            float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
            float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;
            particles[i].position = Quaternion.Euler(highWind[texIndex].GetPixelBilinear(u, v).r * windSpeed,
                                                     highWind[texIndex].GetPixelBilinear(u, v).g * windSpeed, 0.0f) * pos;
        }

        particleSys.SetParticles(particles, numParticles);
    }
}
