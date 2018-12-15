using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PhotonManager : MonoBehaviourPunCallbacks {
    public static string PLAYER_LIVES = "PlayerLives";
    public static string PLAYER_READY = "IsPlayerReady";
    public static string PLAYER_LOADED_LEVEL = "PlayerLoadedLevel";

    public bool AutoConnect = true;

    /// <summary>Used as PhotonNetwork.GameVersion.</summary>
    public byte Version = 1;

    public Transform[] SpawnPoints;
    public Transform[] FighterSpawnPoints;
    public void Start () {
        if (this.AutoConnect) {
            this.ConnectNow ();
        }
    }

    public void ConnectNow () {
        PhotonNetwork.ConnectUsingSettings ();
        PhotonNetwork.GameVersion = this.Version + "." + SceneManagerHelper.ActiveSceneBuildIndex;
    }
    #region PunCallbacks
    public override void OnConnectedToMaster () {
        Hashtable newProps = new Hashtable { { PLAYER_READY, false }, { PLAYER_LOADED_LEVEL, false } };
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

        // Dev code remove this later thanks
        OnReadyButtonClicked ();
    }
    public override void OnDisconnected (DisconnectCause cause) { }
    public override void OnLeftRoom () { }
    public override void OnPlayerEnteredRoom (Photon.Realtime.Player newPlayer) { }

    public override void OnPlayerPropertiesUpdate (Photon.Realtime.Player target, Hashtable changedProps) {
        if (target.ActorNumber != -1) // Player not in room
        {
            int noOfReady = 0;
            int noOfLoaded = 0;
            foreach (Photon.Realtime.Player player in PhotonNetwork.PlayerList) {
                object isPlayerReady;
                if (player.CustomProperties.TryGetValue (PLAYER_READY, out isPlayerReady)) {
                    noOfReady++;
                }
                object isPlayerLoaded;
                if (player.CustomProperties.TryGetValue (PLAYER_LOADED_LEVEL, out isPlayerLoaded)) {
                    noOfLoaded++;
                }
            }
            Debug.Log ("R " + noOfReady + " L " + noOfLoaded);
            if (PhotonNetwork.IsMasterClient && noOfReady == 2 && noOfLoaded == 2) {
                StartCoroutine (DefferedStart ());
            }
        }
    }
    #endregion

    public void OnReadyButtonClicked () {
        Hashtable newProps = new Hashtable { { PLAYER_READY, true } };
        PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);
    }

    public void StartGame () {
        GameManager.Instance.StartGame ();
        Debug.Log ("Start Game");
    }

    private IEnumerator DefferedStart () {
        yield return new WaitForSeconds (0.5f);
        StartGame ();
    }
}