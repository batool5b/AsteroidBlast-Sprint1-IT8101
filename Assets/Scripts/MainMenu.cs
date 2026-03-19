using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private UIDocument m_uiDocument;
    private Button playBtn;

    private void OnEnable()
    {
        m_uiDocument = GetComponent<UIDocument>();
        VisualElement root = m_uiDocument.rootVisualElement;

        playBtn = root.Q<Button>("PlayBtn"); 
        playBtn.clicked += OnPlayClicked;
    }

    private void OnDisable()
    {
        if (playBtn != null)
            playBtn.clicked -= OnPlayClicked;
    }

    private void OnPlayClicked()
    {
        SceneManager.LoadScene(1);
    }
}