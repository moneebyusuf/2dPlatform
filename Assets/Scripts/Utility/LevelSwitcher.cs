using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // ضروري جداً للتعامل مع أرقام المراحل

/// <summary>
/// Class to allow buttons to interact with scene loading
/// </summary>
public class LevelSwitcher : MonoBehaviour
{
    /// <summary>
    /// دالة لتحميل مشهد معين بالاسم (موجودة سابقاً)
    /// </summary>
    public void LoadScene(string sceneName)
    {
        // إذا كان لديك سكربت LevelManager خاص، يمكنك استخدامه هنا
        // LevelManager.LoadScene(sceneName); 

        // أو استخدام الطريقة المباشرة لضمان العمل:
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// دالة جديدة: تنتقل للمرحلة التالية تلقائياً بناءً على الترتيب في Build Settings
    /// </summary>
    public void LoadNextLevel()
    {
        // 1. معرفة رقم المرحلة الحالية (Index)
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // 2. حساب رقم المرحلة القادمة
        int nextSceneIndex = currentSceneIndex + 1;

        // 3. التأكد من أن المرحلة القادمة موجودة في Build Settings
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // إذا انتهت المراحل، عد للقائمة الرئيسية (تأكد أن اسمها MainMenu أو رقمها 0)
            Debug.Log("Finished all levels! Returning to Main Menu.");
            SceneManager.LoadScene(0);
        }
    }
}