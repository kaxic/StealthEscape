using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour
{
    private const string FirstStageSceneName = "Stage01";

    private bool isLoading = false;

    public void StartGame()
    {
        if (isLoading)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(FirstStageSceneName))
        {
            Debug.LogError($"{FirstStageSceneName}がビルド対象に登録されていません。", this);

            return;
        }

        isLoading = true;

        SceneManager.LoadScene(FirstStageSceneName, LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        if (isLoading)
        {
            return;
        }

        Debug.Log("ゲームを終了します。");

        Application.Quit();
    }
}
