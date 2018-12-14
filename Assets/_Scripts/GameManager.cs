using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {
    //------------------------------Singleton--------------------------------//
    public static GameManager Instance { get; private set; }

    public bool IsGameRunning { get; private set; } = false;

    //------------------------------Players--------------------------------//
    private PlayerBoxer player1;
    private PlayerBoxer player2;
    private enum Players { Player1, Player2 }
    private Players CurrentPlayer = Players.Player1;

    //------------------------------Turn States--------------------------------//
    //Attack = Attacking player perform actions
    //Defend = Defending player tries to copy actions
    //Action = Boxer in rink fight each other with pre-determined actions
    //Neutral = no actions, waiting for next round to start
    private enum TurnState { Attack, Defend, Action, Neutral }
    private TurnState CurrentTurnState = TurnState.Neutral;

    //------------------------------Recorded Moves--------------------------------//
    private List<BaseMove> AttackingPlayerMoves = new List<BaseMove>();
    private List<BaseMove> DefendingPlayerMoves = new List<BaseMove>();

    //------------------------------Timers--------------------------------//
    [SerializeField] private int noOfRounds;
    [SerializeField] private int timeTillMatchStart = 3;
    [SerializeField] private int timeBetweenTurns = 1;
    [SerializeField] private int timeAfterMatch = 5;

    private bool timerStart = false;
    private float elapsedTime = 0.0f;


    // Use this for initialization
    void Awake () {
        if (Instance == null)
            Instance = this;
        else
            Debug.LogError("You have two instance of " + this.name + " in this scene.");
    }
	
	// Update is called once per frame
	void Update () {
        if (IsGameRunning)
            GameLoop();

        if (timerStart)
        {
            elapsedTime += Time.deltaTime;
            CheckTimer();
        }
	}

    public void StartGame()
    {
        IsGameRunning = true;
        CurrentTurnState = TurnState.Neutral;
    }

    void GameLoop()
    {
        RunState();
    }

    void RunState()
    {
        switch (CurrentTurnState)
        {
            //Neutral = no actions, waiting for next round to start
            case TurnState.Neutral:
                //Wait for few seconds
                //Ding 
                //CurrentTurnState++ <- goes into attack
                break;

            //Attack = Attacking player perform actions
            case TurnState.Attack:
                //Start Metronome
                Metronome.Instance.StopMetronome();
                Metronome.Instance.StartMetronome();
                
                //Record move everytime timer ticks
                
                //After time, play ding
                
                //CurrentTurnState++ <- goes into defend
                break;

            //Defend = Defending player tries to copy actions
            case TurnState.Defend:
                // Start Metronome
                Metronome.Instance.StopMetronome();
                Metronome.Instance.StartMetronome();

                //Record move everytime timer ticks

                //After time, play ding

                //CurrentTurnState++ <- goes into Action
                break;

            //Action = Boxer in rink fight each other with pre-determined actions
            case TurnState.Action:
                //Ding 
                //Loop through actions one by one and play animations for them
                //Annouce results
                
                //Check if game should end (after no. of rounds? after certain score is reached? Best of 3? 5?)

                //if (IsGameRunning) CurrentTurnState = TurnState.Neutral
                //else go to main menu 
                break;
        }
    }

    void ReadCurrentPlayerMove()
    {

    }

    void CheckTimer()
    {
        if (elapsedTime <= 0)
        {

        }
    }
}
