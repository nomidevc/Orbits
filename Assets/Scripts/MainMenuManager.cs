using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _lastestScoreText;
    [SerializeField] private TextMeshProUGUI _highestScoreText;
    [SerializeField] private Button _startGameBtn;

    [SerializeField] private AudioClip _playBtnClickSound;

    private void Awake()
    {
        if(GameManager.Instance.IsInitialized)
        {
            StartCoroutine(ShowScore());
        }
        else
        {
            _lastestScoreText.text = "0";
            _highestScoreText.text = "0";
        }
    }

    private IEnumerator ShowScore()
    {
        int lastestScore = GameManager.Instance.LastestScore;
        int highestScore = GameManager.Instance.HighestScore;

        if (lastestScore > highestScore)
        {
            GameManager.Instance.HighestScore = lastestScore;
        }
        
        _lastestScoreText.text = GameManager.Instance.LastestScore.ToString();
        _highestScoreText.text = GameManager.Instance.HighestScore.ToString();

        yield return null;
    }

    public void ClickPlayBtn()
    {
        SoundManager.Instance.PlaySound(_playBtnClickSound);
        GameManager.Instance.GoToGameplay();
    }
}
