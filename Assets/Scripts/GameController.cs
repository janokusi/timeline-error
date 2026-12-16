using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Investigation Investigation { get; private set; }

    public DeskUI DeskUI { get; private set; }

    public MinutesPanel MinutesPanel { get; private set; }

    private MinutesState minutesState;
    private bool newClue;

    private void Awake()
    {
        Investigation = new Investigation();

        DeskUI = gameObject.AddComponent<DeskUI>();
        DeskUI.Controller = this;
        DeskUI.BuildUI();

        minutesState = MissMinutesBrain.Start();

        MinutesPanel = gameObject.AddComponent<MinutesPanel>();
        MinutesPanel.Build(DeskUI.CanvasTransform);
    }

    private void Start()
    {
        EnsureEventSystem();

        if (CaseFile.Documents.Count > 0)
        {
            DeskUI.OpenDocument(CaseFile.Documents[0]);
        }
    }

    public void CollectClue(string clueId)
    {
        if (Investigation.TryCollect(clueId))
        {
            newClue = true;
        }
    }

    private void Update()
    {
        CaseFile.Document current = DeskUI.CurrentDocument;
        Senses senses = new Senses
        {
            CollectedClue = newClue,
            ReadingClassified = current != null && current.IsClassified,
        };

        minutesState = MissMinutesBrain.Step(minutesState, senses, Time.deltaTime);
        newClue = false;

        MinutesPanel.Show(minutesState);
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