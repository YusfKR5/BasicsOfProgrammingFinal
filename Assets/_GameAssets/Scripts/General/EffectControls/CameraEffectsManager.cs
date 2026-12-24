using Unity.Cinemachine;
using UnityEngine;

public class CameraEffectsManager : MonoBehaviour
{
    public CinemachineCamera _camera;
    public CinemachineImpulseListener _listener;

    public void ShakeCamera(float force, float duration, CinemachineImpulseSource source, CinemachineImpulseDefinition.ImpulseShapes impulseShape)
    {
        if (source != null)
        {
            source.ImpulseDefinition.ImpulseShape = impulseShape;
            source.ImpulseDefinition.ImpulseDuration = duration;
            source.GenerateImpulseWithForce(force);
        }
    }
}
