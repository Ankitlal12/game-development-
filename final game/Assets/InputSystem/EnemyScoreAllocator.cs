using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class EnemyScoreAllocator : MonoBehaviour
{
    [SerializeField]
    private int _killScore;

    private ScoreManager _scoreManager;

    private void Awake()
    {
        _scoreManager = FindAnyObjectByType<ScoreManager>();        
    }

    public void AllocateScore()
    {
        _scoreManager.AddScore(_killScore);
    }
}
