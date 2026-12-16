using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Investigation Investigation { get; private set; }

    public DeskUI DeskUI { get; private set; }

    public MinutesPanel MinutesPanel { get; private set; }

    public TerminalPanel TerminalPanel { get; private set; }

    public EndPanel EndPanel { get; private set; }
        public DeskArt DeskArt { get; private set; }

    private MinutesState minutesState;
    private bool newClue;
    private Ending ending;

    private void Awake()
    {
        Investigation = new Investigation();

        DeskUI = gameObject.AddComponent<DeskUI>();
        DeskUI.Controller = this;
        DeskUI.BuildUI();

        minutesState = MissMinutesBrain.Start();

        MinutesPanel = gameObject.AddComponent<MinutesPanel>();
        MinutesPanel.Build(DeskUI.CanvasTransform);

        TerminalPanel = gameObject.AddComponent<TerminalPanel>();
        TerminalPanel.Build(DeskUI.CanvasTransform, this);
                DeskArt = gameObject.AddComponent<DeskArt>();
        DeskArt.Build(DeskUI.CanvasTransform);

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
        if (ending != Ending.None)
        {
            return;
        }

        if (minutesState.Phase == MinutesPhase.Caught)
        {
            return;
        }

        if (Investigation.TryCollect(clueId))
        {
            newClue = true;
        }
    }

    public void Choose(Choice choice)
    {
        if (minutesState.Phase == MinutesPhase.Caught)
        {
            return;
        }

        if (ending != Ending.None)
        {
            return;
        }

        ending = Investigation.Decide(choice, Investigation.KeyCluesFound, minutesState.Suspicion);

        switch (ending)
        {
            case Ending.None:
                break;
                        case Ending.Caught:
                ending = Ending.None;
                minutesState = new MinutesState
                {
                    Phase = MinutesPhase.Caught,
                    PhaseTimer = minutesState.PhaseTimer,
                    Suspicion = minutesState.Suspicion
                };
                MinutesPanel.Show(minutesState);
                EndPanel.Show($"CAUGHT in loop {Investigation.Loop}. Press R to reset the timeline.");
                break;
                        case Ending.Obeyed:
                EndPanel.Show("You prune the branch. Miss Minutes smiles. The life you wanted is gone. YOU LOSE. Press R to restart.");
                break;
            case Ending.Resisted:
                EndPanel.Show("You refuse the order. The branch lives, and so does the other you. YOU WIN. Press R to restart.");
                break;
            case Ending.Escaped:
                EndPanel.Show("You slip through the door and vanish into the branch. YOU WIN. Press R to restart.");
                break;
        }
    }

    private void Update()
    {
                TerminalPanel.SetKeyClues(Investigation.KeyCluesFound);

        CaseFile.Document current = DeskUI.CurrentDocument;
        Senses senses = new Senses
        {
            CollectedClue = newClue,
            ReadingClassified = current != null && current.IsClassified,
        };

        if (ending != Ending.None)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Investigation.FullRestart();
                ending = Ending.None;
                minutesState = MissMinutesBrain.Start();
                newClue = false;
                EndPanel.Hide();
                TerminalPanel.Close();

                if (CaseFile.Documents.Count > 0)
                {
                    DeskUI.OpenDocument(CaseFile.Documents[0]);
                }
            }

            return;
        }

        if (minutesState.Phase == MinutesPhase.Caught)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Investigation.ResetLoop();
                minutesState = MissMinutesBrain.Start();
                newClue = false;
                EndPanel.Hide();
                TerminalPanel.Close();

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
