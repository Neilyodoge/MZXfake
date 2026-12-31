using System;
using UnityEngine;

namespace MZXFake.World
{
    [Serializable] public sealed class OriginalRoomArt
    {
        public string id;
        public GameObject environment;
        public Vector3 heroSpawn;
        public Quaternion heroRotation;
        public float[] cameraAngles;
    }
    public sealed class OriginalRoomCatalog : ScriptableObject
    {
        public OriginalRoomArt[] rooms;
        public OriginalRoomArt Find(string id)
        {
            if(rooms!=null)foreach(var room in rooms)if(room.id==id)return room;
            throw new InvalidOperationException("Original room art has not been imported: "+id);
        }
    }
}
