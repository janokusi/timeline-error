using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Investigation Investigation { get; private set; }

    public DeskUI DeskUI { get; private set; }

    public MinutesPanel MinutesPanel { get; private set; }

    public EndPanel EndPanel { get; private set; }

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

        EndPanel = gameObject.AddComponent<EndPanel>();
        EndPanel.Build(DeskUI.CanvasTransform);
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
        if (minutesState.Phase == MinutesPhase.Caught)
        {
            return;
        }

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

        if (minutesState.Phase == MinutesPhase.Caught)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Investigation.ResetLoop();
                minutesState = MissMinutesBrain.Start();
                newClue = false;
                EndPanel.Hide();

                if (CaseFile.Documents.Count > 0)
                {
                    DeskUI.OpenDocument(CaseFile.Documents[0]);
                }
            }

            return;
        }

        minutesState = MissMinutesBrain.Step(minutesState, senses, Time.deltaTime);
        newClue = false;

        if (minutesState.Phase == MinutesPhase.Caught)
        {
            EndPanel.Show($"CAUGHT in loop {Investigation.Loop}. Press R to reset the timeline.");
        }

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
