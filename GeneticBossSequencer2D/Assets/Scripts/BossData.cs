using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NuevoBoss", menuName = "Genetica/BossData")]
public class BossData : ScriptableObject
{
    [SerializeField] public int idBoss;
    [SerializeField] public string nombreBoss;

    [FormerlySerializedAs("hp")]
    [SerializeField] public float vida;

    [FormerlySerializedAs("dmg")]
    [SerializeField] public float dano;

    [FormerlySerializedAs("time")]
    [SerializeField] public float tiempo;

    [FormerlySerializedAs("reward")]
    [SerializeField] public float recompensa;
}
