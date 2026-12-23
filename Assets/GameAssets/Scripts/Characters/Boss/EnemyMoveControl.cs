using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class EnemyMoveControl
{
    public Transform _moveTransform;
    public UnityEvent MoveToPosition;
}
