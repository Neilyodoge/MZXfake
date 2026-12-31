using System.Collections.Generic;
using UnityEngine;

namespace MZXFake.World
{
    public sealed class OriginalWorldMap : MonoBehaviour
    {
        public OriginalWorldNode nodePrefab;
        public OriginalWorldEdge edgePrefab;
        public Transform nodeParent;
        public GameObject canTravelObject;
        public WorldRun run;
        public int NodeCount => nodes.Count;
        public int EdgeCount { get; private set; }
        private readonly List<OriginalWorldNode> nodes=new List<OriginalWorldNode>();
        private void OnEnable(){if(run!=null && run.Session!=null)RefreshNodes();}
        public void RefreshNodes()
        {
            if(run==null || run.Session==null || nodePrefab==null || edgePrefab==null || nodeParent==null)return;
            for(int i=nodeParent.childCount-1;i>=0;i--){var child=nodeParent.GetChild(i).gameObject;child.SetActive(false);Destroy(child);}
            nodes.Clear();EdgeCount=0;
            var layout=run.Session.Layout;
            for(int i=0;i<layout.nodes.Length;i++){var node=Instantiate(nodePrefab,nodeParent);node.gameObject.SetActive(true);node.Setup(i,this);nodes.Add(node);}
            for(int i=0;i<nodes.Count;i++)for(int j=i+1;j<nodes.Count;j++)if(layout.Connected(i,j))
            {var edge=Instantiate(edgePrefab,nodeParent);edge.gameObject.SetActive(true);edge.Setup(nodes[i],nodes[j],this);EdgeCount++;}
            if(canTravelObject!=null)canTravelObject.SetActive(false);
        }
        private void LateUpdate(){foreach(var node in nodes)if(node!=null)node.Refresh();}
    }
}
