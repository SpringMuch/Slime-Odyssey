using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LoadScreen : MonoBehaviour
{
    private Button button;
    [SerializeField] private string levelName = "LevelTest2";
    private void Awake()
    {
        button = GetComponent<Button>();
        
    }
    private void Start()
    {
        button.clicked += () =>
        {
            SceneManager.LoadScene(levelName);
        };
    }
}
