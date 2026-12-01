
using System;
using System.Collections.Generic;

// A spanning tree connects all the vertices in a graph
// without creating any cycles.
//A minimum spanning tree is a spanning tree that connects all the vertices with a minimum total weight.
//The number of edges of the graph that have weight 1 is minimized.

// A2.
//The MST for this graph will have 5 edges as there are 6 vertices.
// V - 1 = 6 - 1 = 5.
// repeating an old edge or vertex.// No old vertex or edge is repeated on each new edge.
// creating a cycle. We need V - 1 edges to connect
// all the vertices.

// A3. From Ephraim (0) to Haran, Prim begins her journey.
//
// Step | Connected     | Edge  | Cost | Total
// 1    | {0}           | 0 - 1 | 7    | 7
// 2    | {0,1}         | 0 - 2 | 9    | 16
// 3    | {0,1,2}       | 2 - 3 | 5    | 21
// 4    | {0,1,2,3}     | 3 - 4 | 10   | 31
// 5    | {0,1,2,3,4}   | 1 - 5 | 20   | 51
//
// Final edges: 0-1, 0-2, 2-3, 3-4, 1-5.
// Total cost: 51 ($51,000).

// A4. Gunnison (5) is the home of the Prim.
//
// Step | Connected     | Edge  | Cost | Total
// 1    | {5}           | 5 - 1 | 20   | 20
// 2    | {5,1}         | 1 - 0 | 7    | 27
// 3    | {5,1,0}       | 0 - 2 | 9    | 36
// 4    | {5,1,0,2}     | 2 - 3 | 5    | 41
// 5    | {5,1,0,2,3}   | 3 - 4 | 10   | 51
//
// The edges are added in a different order,
//However, this total is still 51.
// This happens because Prim finds a minimum spanning
//The 3rd argument is the initial vertex to begin the cycle in the tree, and can be any node.

// A5.
//Using a priority queue, Prim is able to locate the cheapest
// available edge efficiently.
//If there is no priority queue, it would have to search
// through the available edges every time to find
// the edge having the least weight.

// A6.
// The route from Ephraim to Moroni in the MST is:
// 0 -> 2 -> 3 -> 4.
// Cost: 9 + 5 + 10 = 24.
// The cost of the direct edge (0,4) is only 12.
// The MST does not necessarily have the lowest cost.
// between two vertices because it is to help the reader understand that it is actually a comment, not a line.
// Minimize the overall cost of making all the vertices connected.
// Part B


class Edge
{
    public int To;
    public int Weight;

    public Edge(int to, int weight)
    {
        To = to;
        Weight = weight;
    }
}
class MstEdge
{
    public int From;
    public int To;
    public int Weight;

    public MstEdge(int from, int to, int weight)
    {
        From = from;
        To = to;
        Weight = weight;
    }
}


class WeightedGraph
{
    private Dictionary<int, List<Edge>> graph =
        new Dictionary<int, List<Edge>>();

    public int VertexCount
    {
        get { return graph.Count; }
    }

    public void AddVertex(int v)
    {
        if (!graph.ContainsKey(v))
        {
            graph[v] = new List<Edge>();
        }
    }

    public void AddEdge(int u, int v, int weight)
    {
        AddVertex(u);
        AddVertex(v);

        graph[u].Add(new Edge(v, weight));
        graph[v].Add(new Edge(u, weight));
    }

    public void Print()
    {
        foreach (var vertex in graph)
        {
            Console.Write(vertex.Key + " -> ");

            for (int i = 0; i < vertex.Value.Count; i++)
            {
                Edge edge = vertex.Value[i];

                Console.Write(edge.To + "(" + edge.Weight + ")");

                if (i < vertex.Value.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
        }
    }

    public List<MstEdge> Prim(int start)
    {
        List<MstEdge> result = new List<MstEdge>();

        HashSet<int> visited = new HashSet<int>();

        PriorityQueue<MstEdge, int> queue =
            new PriorityQueue<MstEdge, int>();

        if (!graph.ContainsKey(start))
        {
            return result;
        }

        
        visited.Add(start);

       
        foreach (Edge edge in graph[start])
        {
            queue.Enqueue(
                new MstEdge(start, edge.To, edge.Weight),
                edge.Weight
            );
        }

        while (queue.Count > 0)
        {
           
            MstEdge current = queue.Dequeue();

            
            if (visited.Contains(current.To))
            {
                continue;
            }

            
            result.Add(current);

            
            visited.Add(current.To);

            foreach (Edge edge in graph[current.To])
            {
                if (!visited.Contains(edge.To))
                {
                    queue.Enqueue(
                        new MstEdge(
                            current.To,
                            edge.To,
                            edge.Weight
                        ),
                        edge.Weight
                    );
                }
            }
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        WeightedGraph graph = new WeightedGraph();

        string[] towns =
        {
            "Ephraim",
            "Manti",
            "Spring City",
            "Mt. Pleasant",
            "Moroni",
            "Gunnison",
            "Fairview"
        };

        for (int i = 0; i < 6; i++)
        {
            graph.AddVertex(i);
        }

        graph.AddEdge(0, 1, 7);
        graph.AddEdge(0, 2, 9);
        graph.AddEdge(0, 3, 14);
        graph.AddEdge(0, 4, 12);
        graph.AddEdge(1, 4, 15);
        graph.AddEdge(1, 5, 20);
        graph.AddEdge(2, 3, 5);
        graph.AddEdge(2, 4, 13);
        graph.AddEdge(3, 4, 10);
        graph.AddEdge(4, 5, 25);

        Console.WriteLine("Weighted Graph:");
        graph.Print();

       
        Console.WriteLine("\nPrim starting at Ephraim:");

        List<MstEdge> mst0 = graph.Prim(0);

        int total0 = 0;

        foreach (MstEdge edge in mst0)
        {
            Console.WriteLine(
                towns[edge.From] + " - " +
                towns[edge.To] + ": " +
                edge.Weight
            );

            total0 += edge.Weight;
        }

        Console.WriteLine("Total cost: " + total0);
        Console.WriteLine("Number of edges: " + mst0.Count);

        
        Console.WriteLine("\nPrim starting at Gunnison:");

        List<MstEdge> mst5 = graph.Prim(5);

        int total5 = 0;

        foreach (MstEdge edge in mst5)
        {
            Console.WriteLine(
                towns[edge.From] + " - " +
                towns[edge.To] + ": " +
                edge.Weight
            );

            total5 += edge.Weight;
        }

        Console.WriteLine("Total cost: " + total5);
        Console.WriteLine("Number of edges: " + mst5.Count);

        
        Console.WriteLine("\nChecking results:");

        Console.WriteLine(
            "Same total cost: " + (total0 == total5)
        );

        Console.WriteLine(
            "Correct total cost: " +
            (total0 == 51 && total5 == 51)
        );

        Console.WriteLine(
            "Correct number of edges: " +
            (mst0.Count == 5 && mst5.Count == 5)
        );

       
        Console.WriteLine("\nAdding Fairview:");

        graph.AddVertex(6);

        List<MstEdge> mst6 = graph.Prim(0);

        Console.WriteLine("Vertices: " + graph.VertexCount);
        Console.WriteLine("Edges found: " + mst6.Count);
        Console.WriteLine(
            "Edges needed: " + (graph.VertexCount - 1)
        );

        if (mst6.Count < graph.VertexCount - 1)
        {
            Console.WriteLine(
                "The graph is not connected, so there is no spanning tree."
            );
        }
    }
}
//.This is the implementation of Prim with time complexity //.
// is O(E log E), which is equivalent to O(E log V)
// for a connected simple graph.
//
// E is the number of edges.
//V is the number of vertices of the graph.
//
// Each edge can be added to the priority queue and
// removed from it. In these operations, it takes O(log E)
// because the priority queue uses a heap.
// The log comes from moving elements through the heap
// when inserting or removing an edge.
//
//When adding or removing an edge, use the button 