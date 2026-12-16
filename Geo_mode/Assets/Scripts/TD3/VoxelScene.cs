using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class VoxelSphere
{
    public Vector3 center = Vector3.zero;
    public float radius = 5f;

    public bool Contains(Vector3 p)
    {
        return (p - center).sqrMagnitude <= radius * radius;
    }
}

public enum BlendMode { Union, Intersection }

public class VoxelScene : MonoBehaviour
{
    [SerializeField]
    private List<VoxelSphere> spheres = new List<VoxelSphere>()
    {
        new VoxelSphere { center = new Vector3(-2f, 0f, 0f), radius = 4f },
        new VoxelSphere { center = new Vector3( 3f, 0f, 0f), radius = 3f }
    };

    [SerializeField] private BlendMode mode = BlendMode.Union;
    [SerializeField, Range(2, 50)] private int subdivisions = 30;

    void Start()
    {
        Vector3 boxMin = spheres[0].center - Vector3.one * spheres[0].radius;
        Vector3 boxMax = spheres[0].center + Vector3.one * spheres[0].radius;

        foreach (VoxelSphere s in spheres)
        {
            boxMin = Vector3.Min(boxMin, s.center - Vector3.one * s.radius);
            boxMax = Vector3.Max(boxMax, s.center + Vector3.one * s.radius);
        }

        Vector3 boxSize = boxMax - boxMin;
        float maxSize = Mathf.Max(boxSize.x, boxSize.y, boxSize.z);
        float cellSize = maxSize / subdivisions;

        int nx = Mathf.Max(1, Mathf.CeilToInt(boxSize.x / cellSize - 0.001f));
        int ny = Mathf.Max(1, Mathf.CeilToInt(boxSize.y / cellSize - 0.001f));
        int nz = Mathf.Max(1, Mathf.CeilToInt(boxSize.z / cellSize - 0.001f));

        for (int x = 0; x < nx; x++)
            for (int y = 0; y < ny; y++)
                for (int z = 0; z < nz; z++)
                {
                    Vector3 center = boxMin + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * cellSize;

                    if (IsInside(center))
                    {
                        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cube.transform.position = center;
                        cube.transform.localScale = Vector3.one * cellSize;
                        cube.transform.parent = transform;
                    }
                }
    }

    private bool IsInside(Vector3 p)
    {
        switch (mode)
        {
            case BlendMode.Union: return Union(p);
            case BlendMode.Intersection: return Intersection(p);
            default: return false;
        }
    }

    private bool Union(Vector3 p)
    {
        foreach (VoxelSphere s in spheres)
            if (s.Contains(p)) return true;
        return false;
    }

    private bool Intersection(Vector3 p)
    {
        foreach (VoxelSphere s in spheres)
            if (!s.Contains(p)) return false;
        return true;
    }
}
