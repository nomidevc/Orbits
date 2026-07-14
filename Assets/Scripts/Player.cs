using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static event Action OnPlayerColliWithScorePoint;
    public static event Action<Vector3> OnPlayerColliWithObstacle;
    public static event Action OnPlayerChangeOrbit;

    [SerializeField] private List<float> _playerRotationRadius;
    [SerializeField] private Transform _playerRotationPoint;
    [SerializeField] private float _playerRotationSpeed;
    [SerializeField] private float _changeRadiusSpeed;

    private int m_currentPlayerRadiusIndex;
    private int m_radiusIndexDirection = -1;
    private bool m_startPlaying = false;

    private void Awake()
    {
        InitPlayerInNewPosition();
    }

    private void Update()
    {
        RotateAroundRotationPoint();

        AdjustRadiusSmoothly();

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (!m_startPlaying)
            {
                m_startPlaying = true;
                m_currentPlayerRadiusIndex = 0;
                OnPlayerChangeOrbit?.Invoke();
            }
            else ChangePlayerOrbit();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Score")
        {
            OnPlayerColliWithScorePoint?.Invoke();
        }
        else if(collision.gameObject.tag == "Obstacle")
        {
            OnPlayerColliWithObstacle?.Invoke(transform.position);
            Destroy(gameObject);
        }
    }

    private void AdjustRadiusSmoothly()
    {
        if (!m_startPlaying) return;

        // 1. Get the direction from the center to the player
        Vector3 directionFromCenter = (transform.position - _playerRotationPoint.position).normalized;

        if (directionFromCenter == Vector3.zero)
        {
            // If strictly starting at 0,0,0 and the center is also 0,0,0, give it a default starting direction
            directionFromCenter = Vector3.up;
        }

        // 2. Measure current distance and smoothly Lerp towards the target radius
        float currentDistance = Vector3.Distance(transform.position, _playerRotationPoint.position);
        float targetDistance = _playerRotationRadius[m_currentPlayerRadiusIndex];

        float nextDistance = Mathf.Lerp(currentDistance, targetDistance, _changeRadiusSpeed * Time.deltaTime);

        // 3. Apply the newly calculated distance along the direction vector
        transform.position = _playerRotationPoint.position + directionFromCenter * nextDistance;
    }

    private void InitPlayerInNewPosition()
    {
        transform.position = Vector3.zero;
    }

    private void RotateAroundRotationPoint()
    {
        transform.RotateAround(_playerRotationPoint.position, Vector3.forward, _playerRotationSpeed * Time.deltaTime);
    }

    private void ChangePlayerOrbit()
    {
        SetNewRadiusIndex();

        OnPlayerChangeOrbit?.Invoke();
    }

    private void SetNewRadiusIndex()
    {
        if (m_currentPlayerRadiusIndex >= _playerRotationRadius.Count - 1)
        {
            m_radiusIndexDirection = -1;
        }
        
        else if (m_currentPlayerRadiusIndex <= 0)
        {
            m_radiusIndexDirection = 1;
        }

        m_currentPlayerRadiusIndex += m_radiusIndexDirection;
    }
}