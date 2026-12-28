using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PostureComponent : MonoBehaviour
{
    [HideInInspector] public EnemyController enemyController;

    public float _posture;
    public float _targetPosture;
    public float _postureLimit;
    public float _postureChangeDuration = 0.2f;

    public float _stunDuration;

    public Image _postureImage;
    public Image _postureImage2;
    public GameObject _postureBar;

    public Coroutine _postureRecoverRoutine;

    private void Awake()
    {
        enemyController = GetComponent<EnemyController>();
        SetPosture(0f);
        StartCoroutine(SetPostureRoutine());
        _postureRecoverRoutine = StartCoroutine(RecoverPosture());
    }
    private void Update()
    {
        UpdatePostureUI();
    }
    public IEnumerator SetPostureRoutine()
    {
        yield return DOTween.To(() => _posture, x => _posture = x, _targetPosture, _postureChangeDuration).WaitForCompletion();
        _posture = Mathf.Clamp(_posture, 0, _postureLimit);
    }
    public void SetPosture(float posture)
    {
        _targetPosture = posture;
        StartCoroutine(SetPostureRoutine());
    }
    public void AddToPosture(float add)
    {
        if (enemyController._isStunning)
        {
            return;
        }
        _targetPosture = _posture + add;
        _targetPosture = Mathf.Clamp(_targetPosture, 0f, _postureLimit);
        StartCoroutine(SetPostureRoutine());
        if (_targetPosture == _postureLimit)
        {
            StartCoroutine(BreakPosture());
        }
    }
    public void UpdatePostureUI()
    {
        _postureImage.fillAmount = _posture/_postureLimit;
        _postureImage2.fillAmount = _posture/_postureLimit;
    }
    public IEnumerator BreakPosture()
    {
        //Maybe i can spawn a vfx after break.
        enemyController._isStunning = true;
        enemyController.ChangeState(enemyController._idleState);
        yield return DOTween.To(() => _posture, x => _posture = x, 0f, _stunDuration).WaitForCompletion();
        _targetPosture = 0f;
        enemyController._isStunning = false;
    }
    public IEnumerator RecoverPosture()
    {
        while (!enemyController._isDead)
        {
            if (_posture > 0f)
            {
                SetPosture(_posture - 0.075f);
                _posture = Mathf.Clamp(_posture, 0f, _postureLimit);
            }
            yield return new WaitForFixedUpdate();
        }
    }
}
