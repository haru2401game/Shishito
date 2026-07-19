using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeManager : MonoBehaviour
{
    // シングルトンインスタンス
    private static SceneChangeManager m_instance;

    public static SceneChangeManager Instance
    {
        get
        {
            // 存在しない場合は生成
            if (m_instance == null)
            {
                GameObject obj = new GameObject("SceneChangeManager");
                m_instance = obj.AddComponent<SceneChangeManager>();

                DontDestroyOnLoad(obj);
            }

            return m_instance;
        }
    }


    /// <summary>
    /// 指定したシーンへ遷移する
    /// </summary>
    /// <param name="sceneName">遷移先シーン名</param>
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


    private void Awake()
    {
        // 外部生成以外で複製された場合の対策
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
        DontDestroyOnLoad(gameObject);
    }
}