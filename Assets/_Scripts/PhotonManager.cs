using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PhotonManager : MonoBehaviourPunCallbacks {

    public const int PLAYER_MAX_LIVES = 3;
    public const string PLAYER_LIVES = "PlayerLives";
    public const string PLAYER_READY = "IsPlayerReady";
    public const string PLAYER_LOADED_LEVEL = "PlayerLoadedLevel";

    public override void OnConnectedToMaster () {
        Hashtable newProps = new Hashtable { { PLAYER_LIVES, PLAYER_MAX_LIVES }, { PLAYER_READY, false }, { PLAYER_LOADED_LEVEL, false } };
        PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);
    }

    public override void OnJoinedRoom () {
        Hashtable newProps = new Hashtable { { PLAYER_READY, true } };
        PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);

    }

    public override void OnLeftRoom () {

    }
    public override void OnPlayerEnteredRoom (Photon.Realtime.Player newPlayer) {

    }

    public override void OnPlayerPropertiesUpdate (Photon.Realtime.Player target, Hashtable changedProps) {
        if (target.ActorNumber != -1) // Player not in room
        {
            int noOfReady = 0;
            foreach (Photon.Realtime.Player player in PhotonNetwork.PlayerList) {
                object isPlayerReady;
                if (changedProps.TryGetValue (PLAYER_READY, out isPlayerReady)) {
                    noOfReady++;
                }
            }
            if (noOfReady == 2){
                SpawnPlayers();
            }
            if (PhotonNetwork.IsMasterClient){
                StartGame();
            }
        }
    }

    public void SpawnPlayers(){
        PhotonNetwork.Instantiate("Player", Vector3.zero, Quaternion.identity, 0);
    }
    public void StartGame(){
        GameManager.Instance.StartGame();
    }
}