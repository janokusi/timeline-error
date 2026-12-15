using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Investigation Investigation { get; private set; }

    public DeskUI DeskUI { get; private set; }

    private void Awake()
    {
        Investigation = new Investigation();

        DeskUI = gameObject.AddComponent<DeskUI>();
        DeskUI.Controller = this;
        DeskUI.BuildUI();
    }

    private void Start()
    {
        EnsureEventSystem();

        if (CaseFile.Documents.Count > 0)
        {
            DeskUI.OpenDocument(CaseFile.Documents[0]);
        }
    }

    private static void EnsureEventSystem()
    {
        if (EventSystem.current == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}