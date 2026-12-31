using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PostureComponent : MonoBehaviour
{
    [HideInInspector] public EnemyController enemyController;

    public float _posture;
    public float _postureLimit;
    public float _recoverRate = 3.75f;
    public float _stunDuration;

    public Image _postureImage;
    public Image _postureImage2;
    public GameObject _postureBar;

    private Coroutine _breakRoutine;

    private void Awake()
    {
        enemyController = GetComponent<EnemyController>();
        _posture = 0f;
    }

    private void Update()
    {
        if (!enemyController._isStunning && !enemyController._isDead)
            _posture = Mathf.MoveTowards(_posture, 0f, _recoverRate * Time.deltaTime);

        float fill = Mathf.MoveTowards(_postureImage.fillAmount, _posture / _postureLimit, 5f * Time.deltaTime);
        _postureImage.fillAmount = fill;
        _postureImage2.fillAmount = fill;
    }

    public void SetPosture(float posture)
    {
        if (_breakRoutine != null) StopCoroutine(_breakRoutine);
        enemyController._isStunning = false;
        _posture = Mathf.Clamp(posture, 0f, _postureLimit);
    }

    public void AddToPosture(float add)
    {
        if (enemyController._isStunning) return;

        _posture = Mathf.Clamp(_posture + add, 0f, _postureLimit);
        if (_posture >= _postureLimit)
            _breakRoutine = StartCoroutine(BreakPosture());
    }

    private IEnumerator BreakPosture()
    {
        //Maybe I Can Spawn a UI VFX.
        enemyController._isStunning = true;
        enemyController.ChangeState(enemyController._idleState);

        for (float t = 0f; t < _stunDuration; t += Time.deltaTime)
        {
            _posture = Mathf.Lerp(_postureLimit, 0f, t / _stunDuration);
            yield return null;
        }

        _posture = 0f;
        enemyController._isStunning = false;
    }
}