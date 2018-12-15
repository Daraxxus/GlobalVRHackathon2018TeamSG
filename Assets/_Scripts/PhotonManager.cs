using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PhotonManager : MonoBehaviourPunCallbacks {

    public const int PLAYER_MAX_LIVES = 3;
    public const string PLAYER_LIVES = "PlayerLives";
    public const string PLAYER_READY = "IsPlayerReady";
    public const string PLAYER_LOADED_LEVEL = "PlayerLoadedLevel";

    public bool AutoConnect = true;

    /// <summary>Used as PhotonNetwork.GameVersion.</summary>
    public byte Version = 1;

    public Transform[] SpawnPoints;

    public void Start () {
        if (this.AutoConnect) {
            this.ConnectNow ();
        }
    }

    public void ConnectNow () {
        PhotonNetwork.ConnectUsingSettings ();
        PhotonNetwork.GameVersion = this.Version + "." + SceneManagerHelper.ActiveSceneBuildIndex;
    }

    public override void OnConnectedToMaster () {
        Hashtable newProps = new Hashtable { { PLAYER_LIVES, PLAYER_MAX_LIVES }, { PLAYER_READY, false }, { PLAYER_LOADED_LEVEL, false } };
        PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);
        PhotonNetwork.JoinRandomRoom ();
    }

    public override void OnJoinedLobby () {
        PhotonNetwork.JoinRandomRoom ();
    }

    public override void OnJoinRandomFailed (short returnCode, string message) {
        PhotonNetwork.CreateRoom (null, new RoomOptions () { MaxPlayers = 2 }, null);
    }

    public override void OnJoinedRoom () {
        PhotonNetwork.LocalPlayer.NickName = PhotonNetwork.IsMasterClient? "1": "2";
        Hashtable newProps = new Hashtable { { PLAYER_LOADED_LEVEL, true } };
        PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);
    }
    public override void OnDisconnected (DisconnectCause cause) { }
    public override void OnLeftRoom () { }
    public override void OnPlayerEnteredRoom (Photon.Realtime.Player newPlayer) {}

    public override void OnPlayerPropertiesUpdate (Photon.Realtime.Player target, Hashtable changedProps) {
        if (target.ActorNumber != -1) // Player not in room
        {
            int noOfLoaded = 0;
            foreach (Photon.Realtime.Player player in PhotonNetwork.PlayerList) {
                object isPlayerLoaded;
                if (changedProps.TryGetValue (PLAYER_LOADED_LEVEL, out isPlayerLoaded)) {
                    noOfLoaded++;
                }
            }
            if (PhotonNetwork.IsMasterClient && noOfLoaded == 2) {
                StartGame ();
            }
        }
    }

    public void SpawnPlayers () {
        PhotonNetwork.Instantiate ("Player", SpawnPoints[PhotonNetwork.CurrentRoom.PlayerCount - 1].position, Quaternion.identity, 0);
    }
    public void StartGame () {
        GameManager.Instance.StartGame ();
        Debug.Log ("Start Game");
    }
}