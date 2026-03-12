using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Tên scene
    private string sceneLevel = "Level";
<<<<<<< HEAD
    private string sceneIntroduction = "Introduction";
    private string sceneAboutUs = "AboutUs";
=======
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
    private string sceneLevel1 = "Level1";
    private string sceneLevel2 = "Level2";
    private string sceneLevel3 = "Level3";
    private string sceneHome = "Home";

    // Hàm này gắn vào OnClick của Button Play
<<<<<<< HEAD
    public void OnButtonPressed()
    {
        SceneManager.LoadScene(sceneLevel);
    }
    public void OnButtonIntroduction()
    {
        SceneManager.LoadScene(sceneIntroduction);
    }
    public void OnButtonAboutUs()
    {
        SceneManager.LoadScene(sceneAboutUs);
    }
=======
    public void OnPlayButtonPressed()
    {
        SceneManager.LoadScene(sceneLevel);
    }
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
    public void OnPlayButton1()
    {
        SceneManager.LoadScene(sceneLevel1);
    }
    public void OnPlayButton2()
    {
        SceneManager.LoadScene(sceneLevel2);
    }
    public void OnPlayButton3()
    {
        SceneManager.LoadScene(sceneLevel3);
    }
    public void OnHomeButtonPressed()
    {
        SceneManager.LoadScene(sceneHome);
    }
    public void OnOffButtonPressed(GameObject gameObject)
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
<<<<<<< HEAD
    // public void OnQuitButtonPressed()
    // {
    //     Application.Quit();
    // }
=======
    public void OnQuitButtonPressed()
    {
        Application.Quit();
    }
>>>>>>> cb0234142980505834e8d186fb161607fad195e4
}
