using System;
using UnityEngine;

public class DestroyOnParticleEnd : MonoBehaviour
{
    private ParticleSystem _ps;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        if (_ps.isStopped) Destroy(gameObject);
    }
}
