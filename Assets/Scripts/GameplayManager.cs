using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _currentScoreText;
    [SerializeField] private GameObject _scorePointObj;

    private int m_currentScore;

    private void Awake()
    {
        GameManager.Instance.IsInitialized = true;

        m_currentScore = 0;
        _currentScoreText.text = m_currentScore.ToString();
        SpawnScorePoint();
    }

    private void SpawnScorePoint()
    {
        Instantiate(_scorePointObj);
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
