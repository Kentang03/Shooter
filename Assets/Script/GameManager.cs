using Photon.Pun;
using UnityEngine;

public class GameManager : MonoBehaviourPunCallbacks
{
    public GameObject playerPrefabs;
    public Transform spawnPoint1;
    public Transform spawnPoint2;

    public void ConnectToServer()
    {
        PhotonNetwork.ConnectUsingSettings();
        Debug.Log("Connecting...");
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        Debug.Log("Connected to Server");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();
        PhotonNetwork.JoinOrCreateRoom("test", new Photon.Realtime.RoomOptions { MaxPlayers = 2 }, null);
        Debug.Log("Joined Lobby");
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();

        Transform spawnPoint = PhotonNetwork.LocalPlayer.ActorNumber == 1 ? spawnPoint1 : spawnPoint2;

        GameObject player = PhotonNetwork.Instantiate(playerPrefabs.name, spawnPoint.position, Quaternion.identity);
        player.GetComponent<PlayerHealth>().spawnPoint = spawnPoint;

        player.GetComponent<PlayerSetup>().LocalPlayer();

        Debug.Log($"Player {PhotonNetwork.LocalPlayer.ActorNumber} spawned at {(PhotonNetwork.LocalPlayer.ActorNumber == 1 ? "spawnPoint1" : "spawnPoint2")}");
    }
}
