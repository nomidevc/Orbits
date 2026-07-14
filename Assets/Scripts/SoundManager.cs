using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _earnPointSound;
    [SerializeField] private AudioClip _explosionSound;
    [SerializeField] private AudioClip _changeOrbitSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        Player.OnPlayerColliWithObstacle += Player_OnPlayerColliWithObstacle;
        Player.OnPlayerColliWithScorePoint += Player_OnPlayerColliWithScorePoint;
        Player.OnPlayerChangeOrbit += Player_OnPlayerChangeOrbit;
    }


    private void OnDisable()
    {
        Player.OnPlayerColliWithObstacle -= Player_OnPlayerColliWithObstacle;
        Player.OnPlayerColliWithScorePoint -= Player_OnPlayerColliWithScorePoint;
        Player.OnPlayerChangeOrbit -= Player_OnPlayerChangeOrbit;
    }

    private void Player_OnPlayerColliWithObstacle(Vector3 playerPosition)
    {
        PlaySound(_explosionSound);
    }

    private void Player_OnPlayerColliWithScorePoint()
    {
        PlaySound(_earnPointSound);
    }

    private void Player_OnPlayerChangeOrbit()
    {
        PlaySound(_changeOrbitSound);
    }

    public void PlaySound(AudioClip soundToPlay)
    {
        _audioSource.PlayOneShot(soundToPlay);
    }
}
