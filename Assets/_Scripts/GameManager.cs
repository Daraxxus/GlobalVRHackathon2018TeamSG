using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks {
    //------------------------------Singleton--------------------------------//
    public static GameManager Instance { get; private set; }

    public bool IsGameRunning { get; private set; } = false;

    //------------------------------Players--------------------------------//
    public PlayerBoxer Player1 { get; set; }
    public PlayerBoxer Player2 { get; set; }

    private int maxHP = 0;

    public enum Players { Player1, Player2 }
    private Players CurrentPlayer = Players.Player1;

    private Players AttackingPlayer = Players.Player1;
    private Players DefendingPlayer = Players.Player2;
    private List<Players> WinningPlayers = new List<Players> ();
    public int p1Score = 0;
    public int p2Score = 0;

    //------------------------------Turn States--------------------------------//
    //Attack = Attacking player perform actions
    //Defend = Defending player tries to copy actions
    //Action = Boxer in rink fight each other with pre-determined actions
    //Neutral = no actions, waiting for next round to start
    private enum TurnState { Attack, Defend, Action, Neutral }
    private TurnState CurrentTurnState = TurnState.Neutral;

    //------------------------------Recorded Moves--------------------------------//
    public BaseMove moveToAdd { get; private set; } = null;

    private List<BaseMove> AttackingPlayerMoves = new List<BaseMove> ();
    private List<BaseMove> DefendingPlayerMoves = new List<BaseMove> ();

    //------------------------------Timers--------------------------------//
    [SerializeField] private int noOfRounds = 5;
    private int currentRound = 1;
    private int repeatCounter = 0;

    public int CountdownTimer = 0;

    public float entryTime = 3f;

    [SerializeField] private int timeTillMatchStart = 3;
    [SerializeField] private int timeForMatch = 5;
    [SerializeField] private int timeBetweenTurns = 1;
    [SerializeField] private int timeAfterMatch = 5;
    [SerializeField] private float penaltyTime = 0.5f;

    private bool isTimerRunning = false;
    private bool isUnderPenalty = false;
    private bool isReadingMove = false;

    //------------------------------MoveSets Struct for Test--------------------------------//
    [System.Serializable]
    public struct MoveSets {
        [SerializeField] private BaseMove rightPunch;
        [SerializeField] private BaseMove leftPunch;
        [SerializeField] private BaseMove rightDodge;
        [SerializeField] private BaseMove leftDodge;
        [SerializeField] private BaseMove neutral;

        public BaseMove RightPunch { get { return rightPunch; } }
        public BaseMove LeftPunch { get { return leftPunch; } }
        public BaseMove RightDodge { get { return rightDodge; } }
        public BaseMove LeftDodge { get { return leftDodge; } }
        public BaseMove Neutral { get { return neutral; } }
    }

    public MoveSets moveSetsList = new MoveSets ();

    //------------------------------Health Change Delegates--------------------------------//
    public delegate void OnPlayerHealthChange (float num, Players playerToChange);
    public event OnPlayerHealthChange OnPlayerHealthChangeEvent;

    // Use this for initialization
    void Awake () {
        if (Instance == null) {
            Instance = this;
        } else {
            Debug.LogError ("You have two instance of " + this.name + " in this scene.");
        }

        // StartGame ();

        Metronome.Instance.OnBeatDownEvent += RecordCurrentPlayerMove;
    }

    // Update is called once per frame
    void Update () {
        if (PhotonNetwork.IsMasterClient) {
            if (IsGameRunning)
                GameLoop ();
        }
    }

    //------------------------------Game Loop--------------------------------//
    public void StartGame () {
        IsGameRunning = true;
        CurrentTurnState = TurnState.Neutral;

        CurrentPlayer = Players.Player1;
        AttackingPlayer = CurrentPlayer;
        DefendingPlayer = Players.Player2;

        repeatCounter = 0;
        currentRound = 1;
        timeForMatch = 5;
        WinningPlayers.Clear ();
        ResetHealth ();
    }

    void GameLoop () {
        RunState ();
    }

    void RunState () {
        switch (CurrentTurnState) {
            //Neutral = no actions, waiting for next round to start
            case TurnState.Neutral:
                if (!isTimerRunning) {
                    StartCoroutine (NeutralState ());
                }

                break;

                //Attack = Attacking player perform actions
            case TurnState.Attack:
                if (!isTimerRunning) {
                    StartCoroutine (AttackState ());
                }

                ReadCurrentPlayerMove ();
                break;

                //Defend = Defending player tries to copy actions
            case TurnState.Defend:  
                if (!isTimerRunning) {
                    StartCoroutine (DefendState ());
                }

                ReadCurrentPlayerMove ();
                break;

                //Action = Boxer in rink fight each other with pre-determined actions
            case TurnState.Action:
                if (!isTimerRunning) {
                    StartCoroutine (ActionState ());
                }

                break;
        }
    }

    void SwitchCurrentPlayer () {
        CurrentPlayer++;
        if ((int) CurrentPlayer > 1) {
            CurrentPlayer = 0;
        }
    }

    //------------------------------Move Recording--------------------------------//
    void ReadCurrentPlayerMove () {
        if (isReadingMove) {
            //Add reference to player's move proccessor here
            if (Input.GetKeyDown (KeyCode.A) || Input.GetKeyDown (KeyCode.D) || Input.GetKeyDown (KeyCode.Z) || Input.GetKeyDown (KeyCode.D)) {
                if (!Metronome.Instance.Ticked) {
                    if (!isUnderPenalty) {
                        //StartCoroutine (Penalty ());
                    }
                }
            }

            BaseMove move = null;

            switch (CurrentPlayer) {
                case Players.Player1:
                    move = Player1.MyMoveTracker.currentDetectedMove;
                    break;
                case Players.Player2:
                    move = Player2.MyMoveTracker.currentDetectedMove;
                    break;
            }

            if (move != null && !Metronome.Instance.Ticked) {
                if (!isUnderPenalty) {
                    //StartCoroutine(Penalty());
                }
            }
        }
    }

    void RecordCurrentPlayerMove () {
        Debug.Log ("Metronome tick");
        AudioManager.Instance.RPCPlayMetronome ();

        if (!isUnderPenalty) {
            StartCoroutine (RecordWithinTimeFrame ());
        } else {
            moveToAdd = moveSetsList.Neutral;
            AddPlayerMoveToList ();
        }
    }

    void AddPlayerMoveToList () {
        switch (CurrentTurnState) {
            case TurnState.Attack:
                AttackingPlayerMoves.Add (moveToAdd);
                break;

            case TurnState.Defend:
                DefendingPlayerMoves.Add (moveToAdd);
                break;

            case TurnState.Neutral:
            case TurnState.Action:
                return;
        }

        switch (CurrentPlayer) {
            case Players.Player1:
                Player1.PlayPlayerMoveOnNetwork (moveToAdd.Move);
                break;
            case Players.Player2:
                Player2.PlayPlayerMoveOnNetwork (moveToAdd.Move);
                break;
        }
    }

    void SetPlayerHealth () {
        Player1.HP = AttackingPlayerMoves.Count;
        Player2.HP = DefendingPlayerMoves.Count;
        maxHP = Player1.HP;
    }

    void ResetHealth () {
        Player1.HP = 0;
        Player2.HP = 0;
    }

    void CheckMove (BaseMove attackingMove, BaseMove defendingMove) {
        //check if attacking player's move is countered by the defending player
        if (attackingMove.CounterMove != MoveSet.Neutral) {
            //if it is not countered, deal damage to defending player
            if (defendingMove.Move != attackingMove.CounterMove) {
                switch (DefendingPlayer) {
                    case Players.Player1:
                        Player1.HP -= 1;
                        Player1.MyFighter.RPCPlayDamaged ();
                        Player1.FighterAnim.RPCPlayHit ();
                        OnPlayerHealthChangeEvent?.Invoke((float)Player1.HP / maxHP, Players.Player1);
                        break;

                    case Players.Player2:
                        Player2.HP -= 1;
                        Player2.MyFighter.RPCPlayDamaged ();
                        Player2.FighterAnim.RPCPlayHit ();
                        OnPlayerHealthChangeEvent?.Invoke((float)Player2.HP / maxHP, Players.Player2);
                        break;

                }
            }
        }
    }

    Players GetWinner () {
        Players Player1WinCount = 0;
        foreach (Players player in WinningPlayers) {
            if (player == Players.Player1) {
                Player1WinCount += 1;
            }
        }

        if (Player1WinCount > WinningPlayers.Count - Player1WinCount) {
            return Players.Player1;
        } else {
            return Players.Player2;

        }
    }

    //------------------------------Timer Stuff--------------------------------//
    IEnumerator RecordWithinTimeFrame () {
        moveToAdd = null;

        while (Metronome.Instance.Ticked) {
            switch (CurrentPlayer) {
                case Players.Player1:
                    if (moveToAdd == null)
                        moveToAdd = Player1.MyMoveTracker.currentDetectedMove;
                        yield return null;
                    break;
                case Players.Player2:
                    if (moveToAdd == null)
                        moveToAdd = Player2.MyMoveTracker.currentDetectedMove;
                        yield return null;
                    break;
            }

            if (moveToAdd != null)
            {
                break;   
            }

            yield return null;
        }

        if (moveToAdd == null) {
            moveToAdd = moveSetsList.Neutral;
        }

        Debug.Log (string.Format ("{0} did {1}", CurrentPlayer, moveToAdd));
        AddPlayerMoveToList ();
    }

    IEnumerator NeutralState () {
        isTimerRunning = true;

        switch (AttackingPlayer)
        {
            case Players.Player1:
                Player1.MyMoveTracker.RPCAttackMode(true);
                break;

            case Players.Player2:
                Player2.MyMoveTracker.RPCAttackMode(true);
                break;
        }

        switch (DefendingPlayer)
        {
            case Players.Player1:
                Player1.MyMoveTracker.RPCAttackMode(false);
                break;

            case Players.Player2:
                Player2.MyMoveTracker.RPCAttackMode(false);
                break;
        }
     
        TVController.instance?.StartSeq ();
        //Wait for few seconds   
        for (int i = 0; i < timeTillMatchStart; i++) {
            CountdownTimer = timeTillMatchStart - i;
            Debug.Log (CurrentTurnState + " " + (timeTillMatchStart - i));
            //beep
            AudioManager.Instance.RPCPlayBeep ();
            yield return new WaitForSeconds (1);
        }

        //CurrentTurnState++ <- goes into attack
        CurrentTurnState = TurnState.Attack;
        isTimerRunning = false;
    }

    IEnumerator AttackState () {
        isTimerRunning = true;

        Metronome.Instance.StopMetronome ();
        Metronome.Instance.StartMetronome ();
        
        AudioManager.Instance.RPCPlayBell ();
        Debug.Log ("Ding attack start " + CurrentPlayer);
        //AudioManager.Instance.PlayMetronome();
        isReadingMove = true;

        yield return new WaitForSeconds (timeForMatch);

        //After time, play ding
        AudioManager.Instance.RPCPlayBell ();
        //Each turn lasts roughly 5-10s
        isReadingMove = false;
        Metronome.Instance.StopMetronome ();
        Debug.Log ("Ding attack end");
        yield return new WaitForSeconds (timeBetweenTurns);

        //CurrentTurnState++ <- goes into defend
        CurrentTurnState = TurnState.Defend;
        isTimerRunning = false;
        SwitchCurrentPlayer ();
    }

    IEnumerator DefendState () {
        isTimerRunning = true;

        Metronome.Instance.StopMetronome ();
        Metronome.Instance.StartMetronome ();

        AudioManager.Instance.RPCPlayBell ();
        Debug.Log ("Ding defense start " + CurrentPlayer);
        isReadingMove = true;

        yield return new WaitForSeconds (timeForMatch);

        //After time, play ding
        AudioManager.Instance.RPCPlayBell ();
        //Each turn lasts roughly 5-10s
        isReadingMove = false;
        Metronome.Instance.StopMetronome ();
        Debug.Log ("Ding defense end");
        yield return new WaitForSeconds (timeBetweenTurns);

        //CurrentTurnState++ <- goes into defend
        CurrentTurnState = TurnState.Action;
        isTimerRunning = false;
    }

    IEnumerator ActionState () {
        isTimerRunning = true;
        if (Player1.HP == 0 && Player2.HP == 0) {
            SetPlayerHealth ();
        }
        Debug.Log("Current round maxHP is " + maxHP);
        OnPlayerHealthChangeEvent?.Invoke((float)Player1.HP / maxHP, Players.Player1);
        OnPlayerHealthChangeEvent?.Invoke((float) Player2.HP / maxHP, Players.Player2);

        AudioManager.Instance.RPCPlayBell ();
        Debug.Log ("Dingalinga action start");
        Player1.PlayEntryOnNetwork ();
        Player2.PlayEntryOnNetwork ();
        yield return new WaitForSeconds (entryTime);

        if (AttackingPlayerMoves.Count != DefendingPlayerMoves.Count) {
            Debug.LogError ("One or more actions have either been not recorded or over recorded");
        }

        for (int i = 0; i < AttackingPlayerMoves.Count; i++) {
            Debug.Log (AttackingPlayerMoves[i].Move + " goes against " + DefendingPlayerMoves[i].Move);
            switch (AttackingPlayer) {
                case Players.Player1:
                    Player1.PlayMoveOnNetwork (AttackingPlayerMoves[i].Move);
                    Player2.PlayMoveOnNetwork (DefendingPlayerMoves[i].Move);
                    break;
                case Players.Player2:
                    Player1.PlayMoveOnNetwork (DefendingPlayerMoves[i].Move);
                    Player2.PlayMoveOnNetwork (AttackingPlayerMoves[i].Move);
                    break;
            }

            CheckMove (AttackingPlayerMoves[i], DefendingPlayerMoves[i]);

            float attackerLength = 1f;
            switch (AttackingPlayerMoves[i].Move) {
                case MoveSet.RightPunch:
                    attackerLength = 1f;
                    break;
                case MoveSet.LeftPunch:
                    attackerLength = 1.4f;
                    break;
                case MoveSet.DodgeLeft:
                    attackerLength = 0.7f;
                    break;
                case MoveSet.DodgeRight:
                    attackerLength = 0.7f;
                    break;
                case MoveSet.Neutral:
                    attackerLength = 2.1f;
                    break;
            }
            float defenderLength = 1f;
            switch (DefendingPlayerMoves[i].Move) {
                case MoveSet.RightPunch:
                    defenderLength = 1f;
                    break;
                case MoveSet.LeftPunch:
                    defenderLength = 1.4f;
                    break;
                case MoveSet.DodgeLeft:
                    defenderLength = 0.7f;
                    break;
                case MoveSet.DodgeRight:
                    defenderLength = 0.7f;
                    break;
                case MoveSet.Neutral:
                    defenderLength = 2.1f;
                    break;
            }
            yield return new WaitForSeconds ((attackerLength > defenderLength? attackerLength : defenderLength) + 0.3f);
        }
        AudioManager.Instance.RPCPlayBell ();
        Debug.Log ("All actions have been done.");

        if (Player1.HP > 0 && Player2.HP > 0) {
            //if no player is KO-ed yet
            //switch player
            //set turn to attack again

            repeatCounter += 1;
            if (repeatCounter % 2 == 0)
            {
                timeForMatch += 2;
            }

            AttackingPlayer = CurrentPlayer;
            DefendingPlayer = CurrentPlayer == Players.Player1 ? Players.Player2 : Players.Player1;

            AttackingPlayerMoves.Clear ();
            DefendingPlayerMoves.Clear ();

            Player1.MyFighter.RPCResetPos ();
            Player2.MyFighter.RPCResetPos ();

            yield return new WaitForSeconds (1.5f);
            isTimerRunning = false;
            CurrentTurnState = TurnState.Neutral;
        } else {
            //If one player is KO-ed
            if (Player1.HP <= 0) {
                //if player 1 ko player 2 wins
                WinningPlayers.Add (Players.Player2);
                Player1.MyFighter.RPCResetPos (true);
                p2Score++;

                if (TVController.instance != null)
                {
                    foreach (ScoreBoard scoreUp in TVController.instance.scoreBoards)
                    {
                        scoreUp.UpdateBoard(false, p2Score);
                    }
                }

                yield return new WaitForSeconds (2.0f);
            }

            if (Player2.HP <= 0) {
                //if player 2 ko player 1 wins
                WinningPlayers.Add (Players.Player1);
                Player2.MyFighter.RPCResetPos (true);
                p1Score++;

                if (TVController.instance != null)
                {
                    foreach (ScoreBoard scoreUp in TVController.instance.scoreBoards)
                    {
                        scoreUp.UpdateBoard(true, p1Score);
                    }
                }

                yield return new WaitForSeconds (2.0f);
            }

            //move on to next round
            repeatCounter = 0;
            currentRound++;

            //if next round exceeds total number of rounds 
            if (currentRound > noOfRounds || p1Score == 2 || p2Score == 2) {
                if (WinningPlayers.Count == 0) {
                    Debug.LogError ("Something has gone horribly wrong.");
                }

                Players winningPlayer = GetWinner ();
                switch (winningPlayer) {
                    case Players.Player1:
                        Player1.FighterAnim.RPCPlayWin ();
                        Player1.MyAnim.RPCPlayWin ();
                        Player2.MyAnim.RPCPlayLose ();
                        break;
                    case Players.Player2:
                        Player2.FighterAnim.RPCPlayWin ();
                        Player2.MyAnim.RPCPlayWin ();
                        Player1.MyAnim.RPCPlayLose ();
                        break;
                }
                Debug.Log ("Congrats " + winningPlayer + "!");
                Debug.Log ("End game " + (currentRound - 1));
                IsGameRunning = false;
                isTimerRunning = false;
                yield return new WaitForSeconds (5.0f);
                photonView.RPC("DisconnectAllPlayers", RpcTarget.AllViaServer);
            }
            else
            {
                AttackingPlayer = CurrentPlayer;
                DefendingPlayer = CurrentPlayer == Players.Player1 ? Players.Player2 : Players.Player1;

                OnPlayerHealthChangeEvent?.Invoke((float)1.0f, Players.Player1);
                OnPlayerHealthChangeEvent?.Invoke((float)1.0f, Players.Player2);

                AttackingPlayerMoves.Clear ();
                DefendingPlayerMoves.Clear ();
                Debug.Log ("reset me pls");
                Player1.MyFighter.RPCStopDamaged ();
                Player2.MyFighter.RPCStopDamaged ();
                Player1.MyFighter.RPCResetPos ();
                Player2.MyFighter.RPCResetPos ();
                ResetHealth ();

                switch (currentRound) {
                    case 1:
                        timeForMatch = 5;
                        break;
                    case 2:
                        timeForMatch = 8;
                        break;
                    case 3:
                        timeForMatch = 10;
                        break;
                }

                yield return new WaitForSeconds (1.5f);
                isTimerRunning = false;
                CurrentTurnState = TurnState.Neutral;
            }
        }
    }

    [PunRPC]
    private void DisconnectAllPlayers()
    {
        PhotonNetwork.Disconnect();
        SceneManager.LoadScene(0);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        base.OnDisconnected(cause);
        SceneManager.LoadScene(0);
    }

    IEnumerator Penalty () {
        Debug.Log ("PENALTY");
        isUnderPenalty = true;
        yield return new WaitForSeconds (penaltyTime);
        isUnderPenalty = false;
    }
}