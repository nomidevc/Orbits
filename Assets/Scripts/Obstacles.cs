using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacles : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private Transform _rotateTransformPoint;

    private void FixedUpdate()
    {
        transform.RotateAround(_rotateTransformPoint.position, Vector3.forward, _rotateSpeed * Time.fixedDeltaTime);
    }
}
