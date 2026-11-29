using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class OffMesh : MonoBehaviour
{
    [SerializeField] private string fileInput = "Off_Meshes/cube.off";
    [SerializeField] private string fileOutput = "Off_Meshes/test_export.off";
    List<Vector3> vertices = new List<Vector3>();
    List<int> triangles = new List<int>();
    
    void Start()
    {
        Load();
        Center();
        Normalize();
        ComputeNormals();
        RemoveFaces();
        Export(fileOutput);
        Debug.Log($"Sommets : {vertices.Count}, faces : {triangles.Count / 3}");
    }

    //Exercice 1
    private void Load()
    {
        string path = Application.dataPath + "/" + fileInput;
        string[] words = File.ReadAllText(path).Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);

        Debug.Log(words.Length);

        int i = 1; //On ne prend pas la première ligne OFF
        int nbVertices = int.Parse(words[i++]);
        int nbTriangles = int.Parse(words[i++]);
        i++; //On ne prend pas le nombre d'arêtes

        for (int v = 0; v < nbVertices; v++)
        {
            float x = float.Parse(words[i++], CultureInfo.InvariantCulture);
            float y = float.Parse(words[i++], CultureInfo.InvariantCulture);
            float z = float.Parse(words[i++], CultureInfo.InvariantCulture);
            vertices.Add(new Vector3(x, y, z));
        }

        for (int t = 0; t < nbTriangles; t++)
        {
            i++; //On ne prend pas le 3 au début de chaque ligne
            triangles.Add(int.Parse(words[i++]));
            triangles.Add(int.Parse(words[i++]));
            triangles.Add(int.Parse(words[i++]));
        }
    }
    
    //Exercice 2
    private void Center()
    {
        Vector3 total = Vector3.zero;
        foreach (Vector3 v in vertices)
        {
            total += v;
        }
        Vector3 center = total / vertices.Count;

        for (int i = 0; i < vertices.Count; i++)
        {
            vertices[i] -= center;
        }
    }

    //Exercice 3
    private void Normalize()
    {
        float max = 0f;
        foreach (Vector3 v in vertices)
        {
            max = Mathf.Max(max, Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        }

        if (max == 0f) return;
        for (int i = 0;i < vertices.Count;i++)
        {
            vertices[i] /= max;
        }
    }

    //Exercice 4
    private void ComputeNormals()
    {
        int nbT = triangles.Count / 3;
        Vector3[] normals = new Vector3[nbT];

        for (int i = 0; i < nbT; i++)
        {
            Vector3 a = vertices[triangles[3 * i]];
            Vector3 b = vertices[triangles[3 * i + 1]];
            Vector3 c = vertices[triangles[3 * i + 2]];

            normals[i] = Vector3.Cross(b - a, c - a).normalized;
        }
    }

    //Exercice 5
    void Export(string fileName)
    {
        string path = Application.dataPath + "/" + fileName;

        using(StreamWriter sw = new StreamWriter(path))
        {
            sw.WriteLine("OFF");
            sw.WriteLine(vertices.Count + " " + triangles.Count / 3 + " 0");

            foreach (Vector3 v in vertices)
            {
                sw.WriteLine(v.x.ToString(CultureInfo.InvariantCulture) + " " + v.y.ToString(CultureInfo.InvariantCulture) + " " + v.z.ToString(CultureInfo.InvariantCulture));
            }

            for (int i = 0; i < triangles.Count / 3; i++)
            {
                sw.WriteLine("3 " + triangles[3 * i] + " " + triangles[3 * i + 1] + " " + triangles[3 * i + 2]);
            }
        }
    }

    void RemoveFaces()
    {
        int nbF = triangles.Count / 3;
        int n = Random.Range(nbF / 20, nbF / 4); //Valeurs arbitraires
        triangles.RemoveRange(0, 3 * n);

        int[] copy = new int[vertices.Count];
        for (int i = 0; i < copy.Length; i++)
        {
            copy[i] = -1;
        }

        List<Vector3> newVertices = new List<Vector3>();

        for (int i = 0; i < triangles.Count; i++)
        {
            int old = triangles[i];
            if (copy[old] == -1)
            {
                copy[old] = newVertices.Count;
                newVertices.Add(vertices[old]);
            }
            triangles[i] = copy[old];
        }
        vertices = newVertices;
    }
}
