using System;
using System.Collections.Generic;
using UnityEngine;

namespace MZXFake.World
{
    public sealed class WorldSession
    {
        public WorldLayout Layout { get; }
        public int CurrentNode { get; private set; } = -1;
        public bool[] Cleared { get; }
        public int Turn { get; private set; }
        private readonly ZoneSettings zone;
        private readonly DewRandom combatRandom, merchantRandom;
        private readonly List<string> combatPool=new List<string>(), shopPool=new List<string>();
        private readonly Dictionary<string,List<int>> usedAngles=new Dictionary<string,List<int>>();
        public WorldSession(ZoneSettings zone,uint seed,int zoneIndex=0)
        {
            this.zone=zone;
            Layout=OriginalWorldGenerator.Generate(zone,seed,zoneIndex);
            Cleared=new bool[Layout.nodes.Length];
            combatRandom=new DewRandom(unchecked(seed+(uint)-84725));
            merchantRandom=new DewRandom(unchecked(seed+(uint)-84737));
        }

        public bool CanTravel(int node)
        {
            if(node<0 || node>=Layout.nodes.Length || node==CurrentNode)return false;
            if(CurrentNode<0)return node==0;
            return Cleared[CurrentNode] && Layout.Connected(CurrentNode,node);
        }

        // Resolve only when a room is actually visited, using the original persistent random streams.
        public string ResolveRoom(int node)
        {
            if(node<0 || node>=Layout.nodes.Length)throw new ArgumentOutOfRangeException(nameof(node));
            var data=Layout.nodes[node];
            if(!string.IsNullOrEmpty(data.room))return data.room;
            bool shop=data.type==WorldNodeType.Merchant;
            var pool=shop?shopPool:combatPool;var refs=shop?zone.shopRooms:zone.combatRooms;
            if(pool.Count==0)pool.AddRange(refs);
            if(pool.Count==0)throw new InvalidOperationException("Original room pool is empty: "+zone.id);
            int index=(shop?merchantRandom:combatRandom).Range(0,pool.Count);
            data.room=pool[index];pool.RemoveAt(index);Layout.nodes[node]=data;
            return data.room;
        }

        public void Enter(int node)
        {
            if(!CanTravel(node))throw new InvalidOperationException("Destination is unavailable.");
            ResolveRoom(node);
            if(CurrentNode>=0)Turn++;
            CurrentNode=node;
            var data=Layout.nodes[node];data.status=WorldNodeStatus.HasVisited;Layout.nodes[node]=data;
            for(int i=0;i<Layout.nodes.Length;i++)
            {
                if(Layout.Connected(node,i) && Layout.nodes[i].status==WorldNodeStatus.Unexplored)
                {var adjacent=Layout.nodes[i];adjacent.status=WorldNodeStatus.Revealed;Layout.nodes[i]=adjacent;}
            }
        }

        public void ClearCurrent()
        {
            if(CurrentNode<0)throw new InvalidOperationException("No room entered.");
            Cleared[CurrentNode]=true;
        }

        public int CameraAngleIndex(int node,int angleCount)
        {
            if(angleCount<=0)throw new ArgumentOutOfRangeException(nameof(angleCount));
            var data=Layout.nodes[node];if(data.roomRotIndex>=0)return data.roomRotIndex;
            string room=ResolveRoom(node);
            if(!usedAngles.TryGetValue(room,out var used)){used=new List<int>();usedAngles.Add(room,used);}
            var unused=new List<int>();for(int i=0;i<angleCount;i++)if(!used.Contains(i))unused.Add(i);
            if(unused.Count==0){used.Clear();for(int i=0;i<angleCount;i++)unused.Add(i);}
            int chosen=unused[Mathf.Clamp((int)(data.roomRotValue*unused.Count),0,unused.Count-1)];
            used.Add(chosen);data.roomRotIndex=chosen;Layout.nodes[node]=data;return chosen;
        }
    }
}
