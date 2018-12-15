// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OnJoinedInstantiate.cs" company="Exit Games GmbH">
//   Part of: Photon Unity Utilities, 
// </copyright>
// <summary>
//  This component will instantiate a network GameObject when a room is joined
// </summary>
// <author>developer@exitgames.com</author>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

/// <summary>
/// This component will instantiate a network GameObject when a room is joined
/// </summary>
public class PlayerSpawner : MonoBehaviour, IConnectionCallbacks, IMatchmakingCallbacks, ILobbyCallbacks {
	[SerializeField] private PhotonManager photonManager;

	public virtual void OnEnable () {
		PhotonNetwork.AddCallbackTarget (this);
	}

	public virtual void OnDisable () {
		PhotonNetwork.RemoveCallbackTarget (this);
	}

	public void OnJoinedRoom () {
		PhotonNetwork.Instantiate ("Player", photonManager.SpawnPoints[PhotonNetwork.CurrentRoom.PlayerCount - 1].position, photonManager.SpawnPoints[PhotonNetwork.CurrentRoom.PlayerCount - 1].rotation, 0);
	}

	public void OnConnected () { }

	public void OnCustomAuthenticationResponse (Dictionary<string, object> data) { }

	public void OnCustomAuthenticationFailed (string debugMessage) { }

	public void OnConnectedToMaster () { }

	public void OnDisconnected (DisconnectCause cause) { }

	public void OnRegionListReceived (RegionHandler regionHandler) { }

	public void OnRoomListUpdate (List<RoomInfo> roomList) { }

	public void OnFriendListUpdate (List<FriendInfo> friendList) { }

	public void OnJoinedLobby () { }

	public void OnLeftLobby () { }

	public void OnLobbyStatisticsUpdate (List<TypedLobbyInfo> lobbyStatistics) { }

	public void OnCreatedRoom () { }

	public void OnCreateRoomFailed (short returnCode, string message) { }

	public void OnJoinRoomFailed (short returnCode, string message) { }

	public void OnJoinRandomFailed (short returnCode, string message) { }

	public void OnLeftRoom () { }
}