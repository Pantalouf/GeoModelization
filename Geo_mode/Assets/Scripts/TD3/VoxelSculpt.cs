using UnityEngine;
using UnityEngine.InputSystem;

public class VoxelSculpt : MonoBehaviour
{
    [SerializeField] private int gridSize = 20;
    [SerializeField] private float sphereRadius = 5f;
    [SerializeField] private float toolRadius = 2f;

    private float boxHalfSize = 8f;
    private float[,,] potential;
    private Renderer[,,] cubes;
    private float cellSize;
    private Vector3 boxMin;
    private Transform tool;

    void Start()
    {
        cellSize = 2f * boxHalfSize / gridSize;
        boxMin = transform.position - Vector3.one * boxHalfSize;
        potential = new float[gridSize, gridSize, gridSize];
        cubes = new Renderer[gridSize, gridSize, gridSize];

        for (int x = 0; x < gridSize; x++)
            for (int y = 0; y < gridSize; y++)
                for (int z = 0; z < gridSize; z++)
                {
                    Vector3 center = CellCenter(x, y, z);
                    bool inside = (center - transform.position).sqrMagnitude <= sphereRadius * sphereRadius;
                    potential[x, y, z] = inside ? 1f : 0f;

                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = center;
                    cube.transform.localScale = Vector3.one * cellSize;
                    cube.transform.parent = transform;

                    cubes[x, y, z] = cube.GetComponent<Renderer>();
                    cubes[x, y, z].enabled = inside;
                }
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.localScale = Vector3.one * (2f * toolRadius);
        sphere.transform.position = transform.position + new Vector3(0, 0, -sphereRadius);
        tool = sphere.transform;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        Vector3 dir = Vector3.zero;
        if (kb.dKey.isPressed) dir += Vector3.right;
        if (kb.aKey.isPressed) dir += Vector3.left;
        if (kb.wKey.isPressed) dir += Vector3.forward;
        if (kb.sKey.isPressed) dir += Vector3.back;
        if (kb.spaceKey.isPressed) dir += Vector3.up;
        if (kb.fKey.isPressed) dir += Vector3.down;
        tool.position += dir * 5f * Time.deltaTime;
        if (mouse.leftButton.isPressed) Paint(1f);
        if (mouse.rightButton.isPressed) Paint(0f);
    }

    private void Paint(float value)
    {
        for (int x = 0; x < gridSize; x++)
            for (int y = 0; y < gridSize; y++)
                for (int z = 0; z < gridSize; z++)
                {
                    if ((CellCenter(x, y, z) - tool.position).sqrMagnitude <= toolRadius * toolRadius)
                    {
                        potential[x, y, z] = value;
                        cubes[x, y, z].enabled = value > 0.5f;
                    }
                }
    }

    private Vector3 CellCenter(int x, int y, int z)
    {
        return boxMin + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * cellSize;
    }
}