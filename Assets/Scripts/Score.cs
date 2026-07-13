using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] Transform _centerRotationTransform;
    [SerializeField] List<float> _xSpawnPostionList;

    private void Awake()
    {
        SetRandomPositonAndRotation();
    }

    private void SetRandomPositonAndRotation()
    {
        transform.localPosition = Vector3.right * _xSpawnPostionList[Random.Range(0, _xSpawnPostionList.Count)];
        _centerRotationTransform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 37) * 10f);
    }

    public void ScorePointEarned()
    {
        Destroy(_centerRotationTransform.gameObject);
    }
}
