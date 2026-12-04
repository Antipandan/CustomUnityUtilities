using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public static class GameUtilities
{
    /// <summary>
    /// Reloads the current scene
    /// </summary>
    public static void ReloadScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Loads the first scene in the build order. Which is usually the MainMenu
    /// </summary>
    public static void LoadMainMenu()
    {
        LoadScene(0);
    }

    /// <summary>
    /// Loads a scene based on an index
    /// </summary>
    public static void LoadScene(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);    
    }

    /// <summary>
    /// Either loads a scene via a scene name or via a number 
    /// </summary>
    /// <param name="sceneName"></param>
    /// <param name="tryConvert"></param>
    public static void LoadScene(string sceneName, bool tryConvert = false)
    {
        if (tryConvert) TryLoadSceneString(sceneName);
        else SceneManager.LoadScene(sceneName);
        return;
        
        static void TryLoadSceneString(string sceneName)
        {
            if (!int.TryParse(sceneName, out int sceneIndex)) return;
            if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(sceneIndex);
            else SceneManager.LoadScene(sceneName);
        }
    }

    /// <summary>
    /// Sets timeScale to 0f
    /// </summary>
    public static void PauseGame()
    {
        ChangeTimeValue(0);
    }

    /// <summary>
    /// Sets timeScale to 1f
    /// </summary>
    public static void ResumeGame()
    {
        ChangeTimeValue(1f);
    }

    /// <summary>
    /// switches between timeScale of 0f and 1f
    /// </summary>
    public static void SwitchPausePlay()
    {
        float value = Convert.ToByte(Time.timeScale >= 1f ^ true);
        ChangeTimeValue(value);
    }
    
    private static void ChangeTimeValue(float time = 1f)
    {
        Time.timeScale = time;
    }

    /// <summary>
    /// Clamp volume to ensure doesn't surpass 1f or go below 0f
    /// </summary>
    /// <param name="volume">Current volume</param>
    /// <returns>Clamped volume</returns>
    public static float ClampVolume(float volume)
    {
        return Mathf.Clamp(volume, 0f, 1f);
    }

    /// <summary>
    /// Clamp pitch to ensure doesn't surpass 3f or go below -3f
    /// </summary>
    /// <param name="pitch">Current pitch</param>
    /// <returns>Clamped pitch</returns>
    public static float ClampPitch(float pitch)
    {
        return Mathf.Clamp(pitch, -3f, 3f);
    }
}