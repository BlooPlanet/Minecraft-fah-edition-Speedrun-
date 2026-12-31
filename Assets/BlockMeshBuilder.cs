using UnityEngine;

public static class BlockMeshBuilder {
    public static Vector3[] GetUpperFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(0, 1, 0) + blockPos, new Vector3(1,1,0) + blockPos,
            new Vector3(0, 1, 1) + blockPos, new Vector3(1,1,1) + blockPos,
        };
    }
    
    public static Vector3[] GetDownFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(0, 0, 1) + blockPos, new Vector3(1,0,1) + blockPos,
            new Vector3(0, 0, 0) + blockPos, new Vector3(1,0,0) + blockPos,
        };
    }
    
    public static Vector3[] GetForwardFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(0, 1, 1) + blockPos, new Vector3(1,1,1) + blockPos,
            new Vector3(0, 0, 1) + blockPos, new Vector3(1,0,1) + blockPos,
            
        };
    }
    
    public static Vector3[] GetBackFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(0, 0, 0) + blockPos, new Vector3(1,0,0) + blockPos,
            new Vector3(0, 1, 0) + blockPos, new Vector3(1,1,0) + blockPos,
        };
    }
    
    public static Vector3[] GetRightFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(1, 0, 0) + blockPos, new Vector3(1,0,1) + blockPos,
            new Vector3(1, 1, 0) + blockPos, new Vector3(1,1,1) + blockPos,
            
        };
    }
    
    public static Vector3[] GetLeftFaceVertices(Vector3Int blockPos) {
        return new[] {
            new Vector3(0, 1, 0) + blockPos, new Vector3(0,1,1) + blockPos,
            new Vector3(0, 0, 0) + blockPos, new Vector3(0,0,1) + blockPos,
            
            
        };
    }


    public static int[] GetTriangles(int vertexCount) {
        return new[] {
            2 + vertexCount, 1 + vertexCount, 0 + vertexCount,
            1 + vertexCount, 2 + vertexCount, 3 + vertexCount
        };
    }
}