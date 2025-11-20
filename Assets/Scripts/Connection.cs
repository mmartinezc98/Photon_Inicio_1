using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//DEPENDENCIAS
using Photon.Pun;
using Photon.Realtime;

public class Connection : MonoBehaviourPunCallbacks
{
  
    void Start()
    {
       
        PhotonNetwork.ConnectUsingSettings();  //Cargar la configuración de red
        PhotonNetwork.AutomaticallySyncScene=true; //para actualizar la escena automaticamente
        
    }

    // Update is called once per frame
    void Update()
    {
        //SI EL JUGADOR ES EL MASTER Y EL NUMERO DE JUGADORES ES MAYOR QUE UNO, CARGA LA SIGUIENTE ESCENA Y ELIMINA LA DE CONECTARSE+
        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            PhotonNetwork.LoadLevel(1); //carga la siguiente escena en photon, no en el local
            Destroy(this);
        }
    }

    //método del boton de inciciar
    public void ButtonConnect()
    {
        RoomOptions options = new RoomOptions() { MaxPlayers= 2}; //crea un lobby con un numero maximo de jugadores
        PhotonNetwork.JoinOrCreateRoom("Moncloa", options, TypedLobby.Default); //para crear una sala si no la hay o unirse a una si no la encuentra (Nombre, opciones, tipo de habitacion)

    }


    //Para saber si te has conectado a la sala y poner el numero de sala y los jugadores conectados    
    public override void OnJoinedRoom()
    {
        Debug.Log("Conectado a la sala" + PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Actualmente hay" + PhotonNetwork.CurrentRoom.PlayerCount + " jugadores conectados.");
           
        
    }


    public override void OnConnectedToMaster()
    {
        Debug.Log("Conectado al máster");
    }
}
