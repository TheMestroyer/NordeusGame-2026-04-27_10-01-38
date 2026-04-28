using System;
using UnityEngine;

public class EffectParticles : MonoBehaviour
{
    [Serializable]
    public struct StatMaterialEntry
    {
        public StatType stat;
        public Material material;
    }

    [SerializeField] private ParticleSystem buffParticles;
    [SerializeField] private ParticleSystem debuffParticles;
    [SerializeField] private StatMaterialEntry[] buffMaterials;
    [SerializeField] private StatMaterialEntry[] debuffMaterials;

    public void PlayBuff(StatType stat) => Play(buffParticles, buffMaterials, stat);
    public void PlayDebuff(StatType stat) => Play(debuffParticles, debuffMaterials, stat);

    private static void Play(ParticleSystem ps, StatMaterialEntry[] entries, StatType stat)
    {
        if (ps == null) return;

        foreach (var entry in entries)
        {
            if (entry.stat == stat && entry.material != null)
            {
                ps.GetComponent<ParticleSystemRenderer>().material = entry.material;
                break;
            }
        }

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play();
    }
}