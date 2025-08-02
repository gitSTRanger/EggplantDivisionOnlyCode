using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    public void LoadLevel(int sceneId) => SceneManager.LoadScene(sceneId);

    
}
