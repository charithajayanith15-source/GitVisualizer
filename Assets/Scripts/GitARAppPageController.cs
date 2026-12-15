using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum GitARPageAction
{
    None, StartLearning, ModuleSelection, PreTest, PostTest, Settings, About, Exit,
    Module0, Module1, Module2, Module3, Module4, Home, RetryPostTest, RetryQuiz
}

public class GitARPageButton : MonoBehaviour
{
    public GitARPageAction action;
    private void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(InvokeAction);
    }
    private void InvokeAction()
    {
        GitARAppPageController controller = FindFirstObjectByType<GitARAppPageController>();
        if (controller != null) controller.Activate(action);
    }
}

public class GitARAppPageController : MonoBehaviour
{
    private void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("GitAR.Volume", 1f);
        Slider volume = FindFirstObjectByType<Slider>();
        if (volume != null)
        {
            volume.value = AudioListener.volume;
            volume.onValueChanged.AddListener(SetVolume);
        }
        if (SceneManager.GetActiveScene().name == "Results") ShowResults();
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("GitAR.Volume", AudioListener.volume);
        PlayerPrefs.Save();
    }

    public void Activate(GitARPageAction action)
    {
        switch (action)
        {
            case GitARPageAction.StartLearning: case GitARPageAction.Module0: OpenModule(0); break;
            case GitARPageAction.ModuleSelection: SceneManager.LoadScene("ModuleSelection"); break;
            case GitARPageAction.Module1: OpenModule(1); break;
            case GitARPageAction.Module2: OpenModule(2); break;
            case GitARPageAction.Module3: OpenModule(3); break;
            case GitARPageAction.Module4: OpenModule(4); break;
            case GitARPageAction.PreTest: PlayerPrefs.SetInt("GitAR.SelectedModule", 0); SceneManager.LoadScene("PreQuiz"); break;
            case GitARPageAction.PostTest: PlayerPrefs.SetInt("GitAR.SelectedModule", 0); SceneManager.LoadScene("PostQuiz"); break;
            case GitARPageAction.Settings: SceneManager.LoadScene("Settings"); break;
            case GitARPageAction.About: SceneManager.LoadScene("About"); break;
            case GitARPageAction.Home: SceneManager.LoadScene("MainMenu"); break;
            case GitARPageAction.RetryPostTest: SceneManager.LoadScene("PostQuiz"); break;
            case GitARPageAction.RetryQuiz: SceneManager.LoadScene(PlayerPrefs.GetInt("GitAR.LastQuizWasPost", 0) == 1 ? "PostQuiz" : "PreQuiz"); break;
            case GitARPageAction.Exit: Application.Quit(); break;
        }
    }

    private void OpenModule(int index)
    {
        PlayerPrefs.SetInt("GitAR.SelectedModule", index);
        PlayerPrefs.Save();
        if (Application.CanStreamedLevelBeLoaded("ARLearning")) SceneManager.LoadScene("ARLearning");
        else SceneManager.LoadScene(GitARSceneNavigator.ModuleSceneName(index));
    }

    private void ShowResults()
    {
        TMP_Text result = FindText("Result Summary");
        if (result == null) return;
        bool post = PlayerPrefs.GetInt("GitAR.LastQuizWasPost", 0) == 1;
        int score = PlayerPrefs.GetInt("GitAR.LastQuizScore", 0);
        int max = PlayerPrefs.GetInt("GitAR.LastQuizTotal", 5);
        System.Text.StringBuilder details = new System.Text.StringBuilder();
        string current = post ? "GitAR.Post." : "GitAR.Pre.";
        string other = post ? "GitAR.Pre." : "GitAR.Post.";
        for (int i = 0; i < GitLearningContent.ModuleCount; i++)
        {
            int moduleScore = PlayerPrefs.GetInt(current + "Module" + (i + 1), 0);
            int otherScore = PlayerPrefs.GetInt(other + "Module" + (i + 1), -1);
            details.Append(GitLearningContent.ModuleNames[i]).Append(": ").Append(moduleScore).Append("/5");
            if (otherScore >= 0) details.Append("  ·  ").Append(post ? "Pre" : "Post").Append("-Test: ").Append(otherScore).Append("/5");
            details.AppendLine();
        }
        result.text = (post ? "Post-Test" : "Pre-Test") + " result\n\nTotal score: " + score + "/" + max + "\n\n" + details + "\nYour result is saved on this device.";
    }

    private static TMP_Text FindText(string objectName)
    {
        GameObject found = GameObject.Find(objectName);
        return found != null ? found.GetComponent<TMP_Text>() : null;
    }
}

public class GitARSplashController : MonoBehaviour
{
    private void Start() { Invoke(nameof(OpenMenu), 1.8f); }
    private void OpenMenu() { if (SceneManager.GetActiveScene().name == "SplashScreen") SceneManager.LoadScene("MainMenu"); }
}
