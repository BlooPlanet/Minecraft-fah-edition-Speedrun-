using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider))]
public class Chunk : MonoBehaviour {

    [HideInInspector] public Material mat;
    MeshFilter meshFilter;
    MeshCollider meshCollider;
    BlockType[,,] blockList;
    int width = 16, height = 64, depth = 16;
    float scale = 50f;
    int surfaceLevel = 20;
    
    // Start is called before the first frame update
    public void Init() {
        blockList = new BlockType[width, height, depth];
        for (int x = 0; x < width; x++) {
            for (int z = 0; z < depth; z++) {
                for (int y = 0; y < height; y++) {
                    // blockList[x, y, z] = Random.value < 0.01f ? BlockType.Stone : BlockType.None;
                    blockList[x, y, z] = BlockType.None;
                }
            }
        }
        
        // for (int x = 0; x < width; x++) {
        //     for (int z = 0; z < depth; z++) {
        //         for (int y = 0; y < height; y++) {
        //             Debug.Log(new Vector3(x,y,z)  + " at block is "+ blockList[x, y, z]);
        //         }
        //     }
        // }
        
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();
        GetComponent<MeshRenderer>().material = mat;
        Debug.Log(meshFilter);
    }

    public void PlaceBlock(int x, int y ,int z , BlockType block) {
        int localX = (width - 1) - x;
        int localY = (height - 1) - y;
        int localZ = (depth - 1) - z;

        blockList[localX, localY, localZ] = block;
    }

    // Update is called once per frame
    void Update() {
        
    }

    bool InBound(Vector3Int blockPos) {
        return blockPos.x >= 0 && blockPos.x < width && blockPos.y >= 0 && blockPos.y < height && blockPos.z >= 0 &&
               blockPos.z < depth;
    }
    
    BlockType GetBlock(Vector3Int blockPos) {
        if (InBound(blockPos)) {
            return blockList[blockPos.x, blockPos.y, blockPos.z];
        }

        return BlockType.None;
    }

    public void SetBlock(Vector3Int blockCoord, BlockType block) {
        blockList[blockCoord.x, blockCoord.y, blockCoord.z] = block;
    }
    
    public void ConstructMesh() {
        meshCollider.sharedMesh = null;
        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        for (int x = 0; x < width; x++) {
            for (int z = 0; z < depth; z++) {
                for (int y = 0; y < height; y++) {
                    BlockType block = blockList[x, y, z];
                    Vector3Int blockPos = new Vector3Int(x, y, z);
                    
                    if (block != BlockType.None) {
                        Vector3Int upBlockPos = blockPos + Vector3Int.up;
                        Vector3Int downBlockPos = blockPos + Vector3Int.down;
                        Vector3Int forwardBlockPos = blockPos + Vector3Int.forward;
                        Vector3Int backblockPos = blockPos + Vector3Int.back;
                        Vector3Int rightBlockPos = blockPos + Vector3Int.right;
                        Vector3Int leftBlockPos = blockPos + Vector3Int.left;

                        if (GetBlock(upBlockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetUpperFaceVertices(blockPos));
                        }
                        
                        if (GetBlock(downBlockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetDownFaceVertices(blockPos));
                        }

                        if (GetBlock(forwardBlockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetForwardFaceVertices(blockPos));
                        }

                        if (GetBlock(backblockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetBackFaceVertices(blockPos));
                        }
                        
                        if (GetBlock(rightBlockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetRightFaceVertices(blockPos));
                        }
                        
                        if (GetBlock(leftBlockPos) == BlockType.None) {
                            triangles.AddRange(BlockMeshBuilder.GetTriangles(vertices.Count));
                            vertices.AddRange(BlockMeshBuilder.GetLeftFaceVertices(blockPos));
                        }
                    }
                    
                }
            }
        }
        
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }
    
    public void GenerateBlocks() {
        for (int x = 0; x < width; x++) {
            for (int z = 0; z < depth; z++) {
                int px = x + (int)transform.position.x;
                int pz = z + (int)transform.position.z;
                float value = Mathf.PerlinNoise(px / scale, pz / scale);
                int amplitude = + (int)(value * 20) + surfaceLevel;
                for (int y = 0; y < amplitude; y++) {
                    blockList[x, y, z] = BlockType.Stone;
                }
            }
        }
    }
}
