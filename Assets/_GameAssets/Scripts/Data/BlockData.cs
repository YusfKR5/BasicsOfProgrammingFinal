using System;
using Unity.Cinemachine;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class BlockData : ComponentData
{
    [HideInInspector]public string _name = "Block Data";

    [Header("Prefabs")]
    public GameObject _blockVFXPrefab;
    public AudioClip _blockSFXPrefab;
    public GameObject _parryVFXPrefab;
    public AudioClip _parrySFXPrefab;

    public List<BlockDirection> _blockDirections;

    public float _parryStaminaReduce;
    public float _parryWindowStart;
    public float _parryWindowEnd;
    public float _parryCameraShakeForce;
}

[Serializable]
public class BlockDirection
{
    [Header("Block Angles")]
    [Range(-180f, 180f)] public float _minBlockAngle;
    [Range(-180f, 180f)] public float _maxBlockAngle;

    [Header("Block Specs")]
    [Range(0f, 100f)] public float _damageAbsorption;
    [Range(0f, 100f)] public float _knockbackAbsorption;
    [Range(0f, 100f)] public float _blockStaminaCost;
}
