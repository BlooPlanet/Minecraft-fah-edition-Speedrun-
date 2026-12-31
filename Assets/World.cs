using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class World : MonoBehaviour {
    int renderDist = 16;
    public Material chunkMat;

    public Player player;
    Dictionary<Vector3, Chunk> chunkDictionary;
    Vector3 lastChunkCoord;
    
    // Start is called before the first frame update
    void Start() {
        player.transform.position = new Vector3(0, 40, 0);
        lastChunkCoord = player.GetChunkCoord();
        chunkDictionary = new Dictionary<Vector3, Chunk>();
        
        for (int i = 0; i < 8; i++) {
            for (int j = 0; j < 8; j++) {
                Vector3 chunkPos = new Vector3(i * 16, 0, j * 16);
                
                GameObject chunkObj = new GameObject("Chunk" + chunkPos);
                chunkObj.transform.position = chunkPos;
                chunkObj.transform.parent = this.transform;
                Chunk chunk = chunkObj.AddComponent<Chunk>();
                chunk.mat = chunkMat;
                chunk.Init();
                chunk.GenerateBlocks();
                chunk.ConstructMesh();
                chunkDictionary.TryAdd(chunkPos, chunk);
                Debug.Log(chunk);
            }
        }
        StartCoroutine(LoadChunks());
    }

    // Update is called once per frame
    float chunkRefreshRate = 0.5f;
    float chunkRefreshTick = 0;
    
    void Update() {
        chunkRefreshTick += Time.deltaTime;
        if (chunkRefreshTick >= chunkRefreshRate) {
            
            Vector3 currentChunkCoord = player.GetChunkCoord();
            if (lastChunkCoord !=  currentChunkCoord) {
                StartCoroutine(LoadChunks());
                UnLoadChunk();
                Debug.Log("Chunk is loading");
                lastChunkCoord = currentChunkCoord;
            }
            chunkRefreshTick -= chunkRefreshRate;
        }
    }

    IEnumerator LoadChunks() {
        Vector3 playerChunkCoord = player.GetChunkCoord();
        int halfRenderDist = renderDist / 2;
        for (int i = -halfRenderDist; i <= halfRenderDist; i++) {
            for (int j = -halfRenderDist; j <= halfRenderDist; j++) {
                Vector3 chunkPos = new Vector3(i * 16, 0, j * 16) + playerChunkCoord;
                if (chunkDictionary.ContainsKey(chunkPos) == false) {
                    GameObject chunkObj = new GameObject("Chunk" + chunkPos);
                    chunkObj.transform.position = chunkPos;
                    chunkObj.transform.parent = this.transform;
                    Chunk chunk = chunkObj.AddComponent<Chunk>();
                    chunk.mat = chunkMat;
                    chunk.Init();
                    chunk.GenerateBlocks();
                    chunk.ConstructMesh();
                    chunkDictionary.TryAdd(chunkPos, chunk);
                }

                yield return null;
            }
        }    
    }

    bool ChunkInPlayerRenderDistBound(Vector3 chunkPos) {
        Vector3 playerChunkCoord = player.GetChunkCoord();
        int half = renderDist / 2;
        
        float minX = -half * 16 + playerChunkCoord.x;
        float minZ = -half * 16 + playerChunkCoord.z;
        
        float maxX = half * 16 + playerChunkCoord.x;
        float maxZ = half * 16 + playerChunkCoord.z;

        return chunkPos.x >= minX && chunkPos.x <= maxX && chunkPos.z >= minZ && chunkPos.z <= maxZ;
    }
    
    void UnLoadChunk() {
        Vector3[] getChunkPositions = chunkDictionary.Keys.ToArray();
        foreach (var chunkPos in getChunkPositions) {
            if (ChunkInPlayerRenderDistBound(chunkPos) == false) {
                Chunk chunk = null;
                chunkDictionary.Remove(chunkPos, out chunk);
                Destroy(chunk.gameObject);
            }
        }
    }
}
