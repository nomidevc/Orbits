using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _currentScoreText;
    [SerializeField] private GameObject _scorePointObj;

    [SerializeField] private GameObject _explosionPrefab, _scoreEarnParticlePrefab;

    private int m_currentScore;
    private GameObject m_currentSpawnedScorePoint;

    private void Awake()
    {
        GameManager.Instance.IsInitialized = true;

        m_currentScore = 0;
        _currentScoreText.text = m_currentScore.ToString();
        SpawnScorePoint();
    }

    private void OnEnable()
    {
        Player.OnPlayerColliWithObstacle += Player_OnPlayerColliWithObstacle;
        Player.OnPlayerColliWithScorePoint += Player_OnPlayerColliWithScorePoint;
    }

    private void OnDisable()
    {
        Player.OnPlayerColliWithObstacle -= Player_OnPlayerColliWithObstacle;
        Player.OnPlayerColliWithScorePoint -= Player_OnPlayerColliWithScorePoint;
    }

    private void Player_OnPlayerColliWithScorePoint()
    {
        UpdateScorePoint();

        if (m_currentSpawnedScorePoint != null)
        {
            Destroy(m_currentSpawnedScorePoint);
        }
        Instantiate(_scoreEarnParticlePrefab, m_currentSpawnedScorePoint.transform.position , Quaternion.identity);
        SpawnScorePoint();
    }

    private void Player_OnPlayerColliWithObstacle(Vector3 currentPlayerPos)
    {
        Instantiate(_explosionPrefab, currentPlayerPos, Quaternion.identity);
        GameEnded();
    }

    private void SpawnScorePoint()
    {
        m_currentSpawnedScorePoint = Instantiate(_scorePointObj);
    }

    private void UpdateScorePoint()
    {
        m_currentScore += 1;
        _currentScoreText.text = m_currentScore.ToString();
    }

    private IEnumerator GameOver()
    {
        yield return new WaitForSeconds(2f);
        GameManager.Instance.GoToMainMenu();
    }

    public void GameEnded()
    {
        GameManager.Instance.LastestScore = m_currentScore;
        StartCoroutine(GameOver());
    }
}
