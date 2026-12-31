using System;
using System.Collections.Generic;
using UnityEngine;
namespace MZXFake.World
{
public enum WorldNodeType
{
	Start = 0,
	Combat = 1,
	Event = 2,
	Merchant = 100,
	Quest = 101,
	Special = 200,
	ExitBoss = 1000
}

public enum WorldNodeStatus
{
	Unexplored,
	Revealed,
	RevealedFull,
	HasVisited
}

public enum HunterStatus
{
	None = 0,
	AboutToBeTaken = 1,
	Level1 = 100,
	Level2 = 101,
	Level3 = 102
}

 [Serializable] public struct WorldNodeData
 {
  public WorldNodeType type; public WorldNodeStatus status;
  public string room; public float roomRotValue; public int roomRotIndex;
  public Vector2 position;
 }
 [Serializable] public sealed class WorldLayout
 {
  public uint seed; public string zoneId; public WorldNodeData[] nodes;
  public int[] distances; public int bossNode, hunterStartNode;
  public int Distance(int a,int b) => distances[nodes.Length*a+b];
  public bool Connected(int a,int b) => Distance(a,b)==1 || Distance(b,a)==1;
 }
 [Serializable] public sealed class NumberRange { public int minimum, maximum; public Vector2Int AsVector => new Vector2Int(minimum,maximum); }
 [Serializable] public sealed class RoomReference { public string id,scene; }
 [Serializable] public sealed class OriginalZoneDefinition
 {
  public string id; public int zoneTier,useSpecialGeneration,specialNodes,disableRoomModifiers;
  public NumberRange numOfNodes,numOfMerchants,numOfEvents;
  public RoomReference[] rooms,combatRooms,startRooms,bossRooms,shopRooms,eventRooms;
  public ZoneSettings Settings()
  {
   return new ZoneSettings { id=id, numOfNodes=numOfNodes.AsVector, numOfMerchants=numOfMerchants.AsVector,
    numOfEvents=numOfEvents.AsVector, useSpecialGeneration=useSpecialGeneration!=0, specialNodes=specialNodes,
    startRooms=Ids(startRooms),bossRooms=Ids(bossRooms),combatRooms=Ids(combatRooms),shopRooms=Ids(shopRooms),eventRooms=Ids(eventRooms) };
  }
  private static List<string> Ids(RoomReference[] refs) { var r=new List<string>(); if(refs!=null)foreach(var v in refs)r.Add(v.id);return r; }
 }
 public sealed class ZoneSettings
 {
  public string id; public Vector2Int numOfNodes,numOfMerchants,numOfEvents;
  public bool useSpecialGeneration;public int specialNodes;
  public List<string> startRooms,bossRooms,combatRooms,shopRooms,eventRooms;
 }
 [Serializable] public sealed class OriginalWorldDefinition
 {
  public string version; public OriginalZoneDefinition[] zones;
  public static OriginalWorldDefinition Load()
  {
   var asset=Resources.Load<TextAsset>("MZX/OriginalWorldDefinition");
   if(asset==null)throw new InvalidOperationException("Original world definition is missing.");
   return JsonUtility.FromJson<OriginalWorldDefinition>(asset.text);
  }
  public OriginalZoneDefinition Zone(string id) { foreach(var z in zones)if(z.id==id)return z;throw new ArgumentException("Unknown original zone: "+id); }
 }
}
