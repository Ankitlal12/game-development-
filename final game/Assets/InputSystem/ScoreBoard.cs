using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ScoreBoard : MonoBehaviour
{
    private TMP_Text _scoreText;

    private void Awake()
    {
        _scoreText = GetComponent<TMP_Text>();
    }

    public void UpdateScore(ScoreManager scoreManager)
    {
        _scoreText.text = $"Score: {scoreManager.Score}";//using dollar sign infornt of allows us to embed values using curly brackets,
    }
}
