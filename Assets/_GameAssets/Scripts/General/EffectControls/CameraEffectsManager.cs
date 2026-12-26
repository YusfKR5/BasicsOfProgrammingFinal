using Unity.Cinemachine;
using UnityEngine;

public class CameraEffectsManager : MonoBehaviour
{
    public CinemachineCamera _camera;
    public CinemachineImpulseListener _listener;

    public static CameraEffectsManager instance;

    private void Awake()
    {
        #region Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        #endregion
    }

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
