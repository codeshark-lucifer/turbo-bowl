using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Osean : MonoBehaviour
{
    [SerializeField] private int size = 50;
    [SerializeField] private float scale = 1.0f;

    private Mesh mesh;
    private Vector3[] baseVertices; // Original flat mesh
    private Vector3[] vertices;     // Updated each frame
    private Vector2[] uvs;
    private int[] triangles;

    private void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        GenerateMesh();
    }

    private void FixedUpdate()
    {
        UpdateMesh();
    }

    void GenerateMesh()
    {
        baseVertices = new Vector3[(size + 1) * (size + 1)];
        uvs = new Vector2[baseVertices.Length];

        float halfSize = size * scale * 0.5f;
        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                float vx = x * scale - halfSize;
                float vz = z * scale - halfSize;
                baseVertices[i] = new Vector3(vx, 0, vz);
                uvs[i] = new Vector2((float)x / size, (float)z / size);
                i++;
            }
        }

        vertices = new Vector3[baseVertices.Length];

        triangles = new int[size * size * 6];
        int tris = 0;
        int vert = 0;

        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + size + 1;
                triangles[tris + 2] = vert + 1;

                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + size + 1;
                triangles[tris + 5] = vert + size + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }

        mesh.vertices = baseVertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
    }

    void UpdateMesh()
    {
        if (WaveManager.Instance == null) return;

        for (int z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                int i = z * (size + 1) + x;
                Vector3 baseV = baseVertices[i]; // Always start from original mesh
                Vector3 displacement = WaveManager.Instance.GetWaveDisplacement(baseV.x, baseV.z);
                vertices[i] = baseV + displacement;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
    }
}
