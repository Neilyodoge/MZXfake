// Adapted from original ZoneManager.GenerateWorld_Imp (r.1.4.1.2_s).
// Includes graph and room-type allocation; modifier instances are handled separately.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace MZXFake.World
{
 public static class OriginalWorldGenerator
 {
  public const float WorldWidth=240f, WorldHeight=120f;
  private const float ScorePerIsolatedNode=-500f, ScorePerIsolatedImportantNode=-50000f;
  private const int WorldGenerationIterations=300, NodePlacementTries=200;
  public static WorldLayout Generate(ZoneSettings currentZone, uint seed, int currentZoneIndex=0)
  {
		int numOfNodes = new DewRandom(seed + 123).Range(currentZone.numOfNodes.x, currentZone.numOfNodes.y + 1);
		if (currentZone.useSpecialGeneration)
		{
			numOfNodes = currentZone.specialNodes;
		}
		float minDistanceBetweenNode = 375f / (float)numOfNodes;
		float maxDistanceToNearestNode = 750f / (float)numOfNodes;
		float adjacentThreshold = 900f / (float)numOfNodes;
		List<Vector2> nodesTemp = new List<Vector2>();
		List<int> nodeDistanceMatrixTemp = new List<int>();
		List<bool> adjacentMatrix = new List<bool>();
		float bestScore = float.NegativeInfinity;
		List<Vector2> bestNodes = new List<Vector2>();
		int bestExitNode = -1;
		List<int> bestNodeDistanceMatrix = new List<int>();
		float[] scorePerNodeConnection = new float[8] { -3200f, -3200f, -800f, 1200f, 1200f, 0f, -3200f, -3200f };
		bool isRandomAlgorithm = false;
		int nonRandomWNodes = 0;
		int nonRandomHNodes = 0;
		float cellSizeWidth = 0f;
		float cellSizeHeight = 0f;
		int startNodeMarginDistance = 1;
		if (!isRandomAlgorithm && !currentZone.useSpecialGeneration)
		{
			float num = Mathf.Sqrt((float)numOfNodes / 2f);
			nonRandomWNodes = Mathf.RoundToInt(num * 2f);
			nonRandomHNodes = Mathf.RoundToInt(num);
			numOfNodes = nonRandomHNodes * nonRandomWNodes;
			cellSizeWidth = WorldWidth / (float)nonRandomWNodes;
			cellSizeHeight = WorldHeight / (float)nonRandomHNodes;
			adjacentThreshold = (cellSizeWidth + cellSizeHeight) * 0.65f;
			minDistanceBetweenNode = Mathf.Min(cellSizeWidth, cellSizeHeight) * 0.55f;
		}
		bool[] isIsolated = null;
		bool[] isExplored = null;
		if (currentZone.useSpecialGeneration)
		{
			for (int i = 0; i < numOfNodes; i++)
			{
				bestNodes.Add(new Vector2(WorldWidth / 2f, WorldHeight / 2f));
			}
			nodesTemp.AddRange(bestNodes);
			bestExitNode = numOfNodes - 1;
			UpdateAdjacent();
			CalculateDistance(bestExitNode);
			bestNodeDistanceMatrix.AddRange(nodeDistanceMatrixTemp);
		}
		else
		{
			isIsolated = new bool[numOfNodes];
			isExplored = new bool[numOfNodes];
			for (int iteration = 0; iteration < WorldGenerationIterations; iteration++)
			{
				DewRandom random = new DewRandom((uint)(seed + iteration * 1000));
				float score = 0f;
				nodesTemp.Clear();
				if (isRandomAlgorithm)
				{
					Vector2 range = new Vector2(20f, 50f);
					if (random.Value() > 0.5f)
					{
						nodesTemp.Add(new Vector2(random.Range(range.x, range.y), random.Range(range.x, range.y)));
						nodesTemp.Add(new Vector2(WorldWidth - random.Range(range.x, range.y), WorldHeight - random.Range(range.x, range.y)));
					}
					else
					{
						nodesTemp.Add(new Vector2(WorldWidth - random.Range(range.x, range.y), random.Range(range.x, range.y)));
						nodesTemp.Add(new Vector2(random.Range(range.x, range.y), WorldHeight - random.Range(range.x, range.y)));
					}
					if (random.Value() < 0.5f)
					{
						List<Vector2> list = nodesTemp;
						List<Vector2> list2 = nodesTemp;
						Vector2 vector = nodesTemp[1];
						Vector2 vector2 = nodesTemp[0];
						Vector2 vector3 = (list[0] = vector);
						vector3 = (list2[1] = vector2);
					}
					int addedNodes = nodesTemp.Count;
					for (int j = 0; j < numOfNodes - addedNodes; j++)
					{
						GetRandomNodePosWithMinDistance(out var pos, random);
						nodesTemp.Add(pos);
					}
				}
				else
				{
					for (int x = 0; x < nonRandomWNodes; x++)
					{
						for (int y = 0; y < nonRandomHNodes; y++)
						{
							float margin = 0.05f;
							nodesTemp.Add(new Vector2(cellSizeWidth * (float)x + random.Range(cellSizeWidth * margin, cellSizeWidth * (1f - margin)), cellSizeHeight * (float)y + random.Range(cellSizeHeight * margin, cellSizeHeight * (1f - margin))));
						}
					}
					for (int i2 = nodesTemp.Count - 1; i2 >= 0; i2--)
					{
						for (int k = 0; k < nodesTemp.Count; k++)
						{
							if (i2 != k && Vector2.SqrMagnitude(nodesTemp[i2] - nodesTemp[k]) < minDistanceBetweenNode * minDistanceBetweenNode)
							{
								nodesTemp.RemoveAt(i2);
								score += ScorePerIsolatedNode;
								break;
							}
						}
					}
					if (random.Value() < 0.5f)
					{
						List<Vector2> list3 = nodesTemp;
						List<Vector2> list2;
						int index = (list2 = nodesTemp).Count - 1;
						List<Vector2> list4 = nodesTemp;
						Vector2 vector2 = list4[list4.Count - 1];
						Vector2 vector = nodesTemp[0];
						Vector2 vector3 = (list3[0] = vector2);
						vector3 = (list2[index] = vector);
					}
				}
				UpdateAdjacent();
				for (int l = 0; l < nodesTemp.Count; l++)
				{
					int numOfConnected = 0;
					for (int m = 0; m < nodesTemp.Count; m++)
					{
						if (adjacentMatrix[nodesTemp.Count * l + m])
						{
							numOfConnected++;
						}
					}
					score += scorePerNodeConnection[Mathf.Clamp(numOfConnected, 0, scorePerNodeConnection.Length - 1)];
				}
				for (int n = 0; n < nodesTemp.Count; n++)
				{
					isIsolated[n] = true;
					isExplored[n] = false;
				}
				isIsolated[0] = false;
				ExploreIndex(0);
				for (int i3 = isIsolated.Length - 1; i3 >= 0; i3--)
				{
					if (isIsolated[i3])
					{
						score = ((i3 > 2) ? (score + ScorePerIsolatedNode) : (score + ScorePerIsolatedImportantNode));
					}
				}
				CalculateDistance(-1);
				List<int> needToTraverse = new List<int>();
				Queue<int> floodFillQueue = new Queue<int>();
				List<int> exitCandidates = new List<int>();
				for (int num2 = 1; num2 < nodesTemp.Count; num2++)
				{
					exitCandidates.Add(num2);
				}
				int exitNode = Dew.SelectBestWithScore(exitCandidates, delegate(int num4, int _)
				{
					float score2 = 0f;
					int num3 = GetDistanceTemp(0, num4);
					int num5 = 5 + ((!isRandomAlgorithm) ? startNodeMarginDistance : 0);
					if (num3 == num5)
					{
						score2 += 1000f;
					}
					else
					{
						score2 -= 500 * Mathf.Abs(num3 - num5);
					}
					CheckIsolatedNodes(num4);
					CheckIsolatedNodes(0);
					floodFillQueue.Clear();
					needToTraverse.Clear();
					int num6 = 0;
					for (int num7 = 0; num7 < nodesTemp.Count; num7++)
					{
						if (GetDistanceTemp(num4, num7) == 1)
						{
							num6++;
						}
					}
					if (num6 == 2 || num6 == 3)
					{
						score2 += 100f;
					}
					else
					{
						score2 -= 50f * Mathf.Abs((float)num6 - 2.5f);
					}
					return score2;
				}, 0f, random);
				if (!isRandomAlgorithm)
				{
					int toExitOriginal = GetDistanceTemp(0, exitNode);
					int swapTarget = Dew.SelectBestIndexWithScore(nodesTemp, delegate(Vector2 _, int num3)
					{
						if (num3 == 0)
						{
							return 0f;
						}
						if (num3 == exitNode)
						{
							return float.NegativeInfinity;
						}
						return (GetDistanceTemp(0, num3) == startNodeMarginDistance && GetDistanceTemp(num3, exitNode) < toExitOriginal) ? 100f : float.NegativeInfinity;
					}, 0.1f, random);
					List<Vector2> list5 = nodesTemp;
					List<Vector2> list2 = nodesTemp;
					int index = swapTarget;
					Vector2 vector = nodesTemp[swapTarget];
					Vector2 vector2 = nodesTemp[0];
					Vector2 vector3 = (list5[0] = vector);
					vector3 = (list2[index] = vector2);
					UpdateAdjacent();
				}
				CalculateDistance(exitNode);
				int distToBoss = GetDistanceTemp(0, exitNode);
				for (int i4 = 1; i4 < nodesTemp.Count; i4++)
				{
					if (GetDistanceTemp(0, i4) > distToBoss + 1)
					{
						score -= 1000f;
					}
				}
				int baseDistance = GetDistanceTemp(0, exitNode);
				for (int i5 = 1; i5 < nodesTemp.Count; i5++)
				{
					if (i5 == exitNode)
					{
						continue;
					}
					int fromStart = GetDistanceTemp(0, i5);
					int toExit = GetDistanceTemp(i5, exitNode);
					if (fromStart >= 2)
					{
						int sumDistance = fromStart + toExit;
						if (sumDistance >= baseDistance)
						{
							score += (float)(-2000 * (sumDistance - baseDistance));
						}
					}
				}
				if (score > bestScore)
				{
					bestScore = score;
					bestExitNode = exitNode;
					bestNodeDistanceMatrix.Clear();
					bestNodeDistanceMatrix.AddRange(nodeDistanceMatrixTemp);
					bestNodes.Clear();
					bestNodes.AddRange(nodesTemp);
				}
				void CheckIsolatedNodes(int specialIndex)
				{
					needToTraverse.Clear();
					for (int num3 = 1; num3 < nodesTemp.Count; num3++)
					{
						if (num3 != specialIndex)
						{
							needToTraverse.Add(num3);
						}
					}
					floodFillQueue.Enqueue((specialIndex == 0) ? 1 : 0);
					int j2;
					while (floodFillQueue.TryDequeue(out j2))
					{
						for (int k2 = needToTraverse.Count - 1; k2 >= 0; k2--)
						{
							if (GetDistanceTemp(j2, needToTraverse[k2]) == 1)
							{
								floodFillQueue.Enqueue(needToTraverse[k2]);
								needToTraverse.RemoveAt(k2);
							}
						}
					}
					score -= needToTraverse.Count * 5000;
				}
			}
		}
		Bounds bounds = default(Bounds);
		foreach (Vector2 node in bestNodes)
		{
			bounds.Encapsulate(new Vector2(node.x - WorldWidth * 0.5f, node.y - WorldHeight * 0.5f));
		}
		for (int i6 = 0; i6 < bestNodes.Count; i6++)
		{
			bestNodes[i6] -= (Vector2)bounds.center;
		}
		List<int> emptyNodes = new List<int>();
		WorldNodeData[] newNodes = new WorldNodeData[bestNodes.Count];
		DewRandom roomRotRandom = new DewRandom(seed + 16161);
		for (int i7 = 0; i7 < bestNodes.Count; i7++)
		{
			newNodes[i7].position = bestNodes[i7];
			newNodes[i7].status = WorldNodeStatus.Unexplored;
			newNodes[i7].roomRotValue = roomRotRandom.Value();
			newNodes[i7].roomRotIndex = -1;
			emptyNodes.Add(i7);
		}
		emptyNodes.Remove(0);
		newNodes[0].type = WorldNodeType.Start;
		if (currentZone.startRooms == null || currentZone.startRooms.Count == 0)
		{
			Debug.LogWarning(currentZone.id + " does not have start rooms");
		}
		else
		{
			newNodes[0].room = currentZone.startRooms[new DewRandom(seed + 315).Range(0, currentZone.startRooms.Count)];
		}
		newNodes[0].status = WorldNodeStatus.Unexplored;
		emptyNodes.Remove(bestExitNode);
		newNodes[bestExitNode].type = WorldNodeType.ExitBoss;
		if (currentZone.bossRooms == null || currentZone.bossRooms.Count == 0)
		{
			Debug.LogWarning(currentZone.id + " does not have exit boss rooms");
		}
		else
		{
			newNodes[bestExitNode].room = currentZone.bossRooms[new DewRandom(seed + 912).Range(0, currentZone.bossRooms.Count)];
		}
		newNodes[bestExitNode].status = WorldNodeStatus.Revealed;
		var nodeDistanceMatrix = bestNodeDistanceMatrix;
		int furthestFromExit = Dew.SelectBestIndexWithScore((IList<WorldNodeData>)newNodes, (Func<WorldNodeData, int, float>)((WorldNodeData _, int num3) => nodeDistanceMatrix[newNodes.Length * num3 + bestExitNode]), 0.01f, new DewRandom(seed + 513));
		int hunterStartNodeIndex = furthestFromExit;
		if (hunterStartNodeIndex != 0 && hunterStartNodeIndex != bestExitNode)
		{
			emptyNodes.Remove(hunterStartNodeIndex);
			newNodes[hunterStartNodeIndex].type = WorldNodeType.Combat;
		}
		if (!currentZone.useSpecialGeneration)
		{
			DewRandom random2 = new DewRandom(seed + 234);
			int numOfShops = random2.Range(currentZone.numOfMerchants.x, currentZone.numOfMerchants.y + 1);
			for (int i9 = 0; i9 < numOfShops; i9++)
			{
				int nodeIndex;
				if (currentZoneIndex <= 0)
				{
					int ii = Dew.SelectBestIndexWithScore(emptyNodes, (int i15, int _) => Mathf.Min(nodeDistanceMatrix[i15], 3), 0.4f, random2);
					nodeIndex = emptyNodes[ii];
					emptyNodes.RemoveAt(ii);
				}
				else
				{
					int ii2 = random2.Range(0, emptyNodes.Count);
					nodeIndex = emptyNodes[ii2];
					emptyNodes.RemoveAt(ii2);
				}
				newNodes[nodeIndex].type = WorldNodeType.Merchant;
			}
			int numOfChallenges = random2.Range(currentZone.numOfEvents.x, currentZone.numOfEvents.y + 1);
			for (int i10 = 0; i10 < numOfChallenges; i10++)
			{
				int ii3 = random2.Range(0, emptyNodes.Count);
				int nodeIndex2 = emptyNodes[ii3];
				emptyNodes.RemoveAt(ii3);
				newNodes[nodeIndex2].type = WorldNodeType.Event;
				if (currentZone.eventRooms == null || currentZone.eventRooms.Count == 0)
				{
					Debug.LogWarning(currentZone.id + " does not have challenge rooms");
				}
				else
				{
					newNodes[nodeIndex2].room = currentZone.eventRooms[random2.Range(0, currentZone.eventRooms.Count)];
				}
			}
		}
		foreach (int i11 in emptyNodes)
		{
			newNodes[i11].type = WorldNodeType.Combat;
		}
		emptyNodes.Clear();
		return new WorldLayout { seed=seed, zoneId=currentZone.id, nodes=newNodes, distances=bestNodeDistanceMatrix.ToArray(), bossNode=bestExitNode, hunterStartNode=hunterStartNodeIndex };

		void CalculateDistance(int num6)
		{
			int n2 = nodesTemp.Count;
			List<int> d = nodeDistanceMatrixTemp;
			d.Clear();
			for (int num3 = 0; num3 < n2 * n2; num3++)
			{
				d.Add(0);
			}
			for (int num4 = 0; num4 < n2; num4++)
			{
				for (int num5 = 0; num5 < n2; num5++)
				{
					int index2 = num4 * n2 + num5;
					if (num4 == num5)
					{
						d[index2] = 0;
					}
					else if (num4 == num6)
					{
						d[index2] = 10000;
					}
					else if (adjacentMatrix[index2])
					{
						d[index2] = 1;
					}
					else
					{
						d[index2] = 10000;
					}
				}
			}
			for (int num7 = 0; num7 < n2; num7++)
			{
				for (int s = 0; s < n2; s++)
				{
					for (int e = 0; e < n2; e++)
					{
						if (d[s * n2 + e] > d[s * n2 + num7] + d[num7 * n2 + e])
						{
							d[s * n2 + e] = d[s * n2 + num7] + d[num7 * n2 + e];
						}
					}
				}
			}
		}
		void ExploreIndex(int num3)
		{
			isExplored[num3] = true;
			for (int num4 = 0; num4 < nodesTemp.Count; num4++)
			{
				if (adjacentMatrix[nodesTemp.Count * num3 + num4])
				{
					isIsolated[num4] = false;
					if (!isExplored[num4])
					{
						ExploreIndex(num4);
					}
				}
			}
		}
		int GetDistanceTemp(int from, int to)
		{
			return nodeDistanceMatrixTemp[from * nodesTemp.Count + to];
		}
		bool GetRandomNodePosWithMinDistance(out Vector2 candidate, DewRandom dewRandom)
		{
			candidate = default(Vector2);
			for (int num3 = 0; num3 < NodePlacementTries; num3++)
			{
				if (nodesTemp.Count > 0)
				{
					Vector2 basis = nodesTemp[dewRandom.Range(0, nodesTemp.Count)];
					bool outOfBounds = true;
					for (int num4 = 0; num4 < 10; num4++)
					{
						candidate = basis + dewRandom.InsideUnitCircle().normalized * dewRandom.Range(minDistanceBetweenNode, maxDistanceToNearestNode);
						if (candidate.x >= 0f && candidate.x <= WorldWidth && candidate.y >= 0f && candidate.y <= WorldHeight)
						{
							outOfBounds = false;
							break;
						}
					}
					if (outOfBounds)
					{
						continue;
					}
				}
				else
				{
					candidate = new Vector2(dewRandom.Range(0f, WorldWidth), dewRandom.Range(0f, WorldHeight));
				}
				bool tooClose = false;
				float sqrDistToNearest = 0f;
				foreach (Vector2 c in nodesTemp)
				{
					float sqrDist = Vector2.SqrMagnitude(candidate - c);
					sqrDistToNearest = Mathf.Min(sqrDistToNearest, sqrDist);
					if (sqrDist < minDistanceBetweenNode * minDistanceBetweenNode)
					{
						tooClose = true;
					}
				}
				if (!tooClose && !(sqrDistToNearest > maxDistanceToNearestNode * maxDistanceToNearestNode))
				{
					return true;
				}
			}
			return false;
		}
		void UpdateAdjacent()
		{
			adjacentMatrix.Clear();
			for (int num3 = 0; num3 < nodesTemp.Count; num3++)
			{
				Vector2 from = nodesTemp[num3];
				for (int num4 = 0; num4 < nodesTemp.Count; num4++)
				{
					Vector2 to = nodesTemp[num4];
					if (num3 == num4)
					{
						adjacentMatrix.Add(item: false);
					}
					else
					{
						adjacentMatrix.Add(Vector2.SqrMagnitude(from - to) < adjacentThreshold * adjacentThreshold);
					}
				}
			}
			for (int num5 = 0; num5 < nodesTemp.Count; num5++)
			{
				for (int num6 = 0; num6 < nodesTemp.Count; num6++)
				{
					Vector2 dir0 = nodesTemp[num6] - nodesTemp[num5];
					if (adjacentMatrix[num5 * nodesTemp.Count + num6])
					{
						for (int num7 = 0; num7 < nodesTemp.Count; num7++)
						{
							if (num6 != num7 && adjacentMatrix[num5 * nodesTemp.Count + num7])
							{
								Vector2 dir1 = nodesTemp[num7] - nodesTemp[num5];
								if (Vector2.Angle(dir0, dir1) < 20f && dir0.sqrMagnitude > dir1.sqrMagnitude)
								{
									adjacentMatrix[num5 * nodesTemp.Count + num6] = false;
									adjacentMatrix[num6 * nodesTemp.Count + num5] = false;
									break;
								}
							}
						}
					}
				}
			}
		}
  }
 }
 internal static class Dew
 {
	public static int SelectBestIndexWithScore<T>(IList<T> list, Func<T, int, float> scoreFunc, float fuzziness = 0f, DewRandom random = null)
	{
		if (random == null)
		{
			random = DewRandom.instance;
		}
		int best = 0;
		float bestScore = float.NegativeInfinity;
		for (int i = 0; i < list.Count; i++)
		{
			T item = list[i];
			float score = scoreFunc(item, i);
			score *= 1f + random.Range(0f - fuzziness, fuzziness);
			if (score > bestScore)
			{
				bestScore = score;
				best = i;
			}
		}
		return best;
	}

 public static T SelectBestWithScore<T>(IList<T> list, Func<T,int,float> scoreFunc, float fuzziness, DewRandom random) => list[SelectBestIndexWithScore(list,scoreFunc,fuzziness,random)];

 }
}
