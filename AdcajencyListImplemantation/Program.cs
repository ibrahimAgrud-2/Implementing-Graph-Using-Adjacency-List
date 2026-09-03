using System;
using System.Collections.Generic;

namespace GraphImplementation
{

    class Program
    {

        public class Graph
        {
            
            public enum GraphDirectionType {enDirected=1,eUndirected=2}; 

            public GraphDirectionType enGraphDirectionType;



            Dictionary<string,List<Tuple<string,int>>>adjacencyList;

            List<string> Vertices;

          
            public Graph(List<string> vertices,GraphDirectionType enGraphDirectionType)
            {
         
                adjacencyList=new  Dictionary<string,List<Tuple<string,int>>>();
                Vertices=vertices;
                this.enGraphDirectionType=enGraphDirectionType;


            for (int i = 0; i < vertices.Count; i++)
            {
   
                adjacencyList[vertices[i]]=new List<Tuple<string, int>>();
            }
            }

            public void AddEdge(string node1,string node2,int connectionValue)
            {

               if(!adjacencyList.ContainsKey(node1))
                {
                    return;
                }
     
                   adjacencyList[node1].Add(new Tuple<string, int>(node2,connectionValue));

                if(this.enGraphDirectionType==GraphDirectionType.eUndirected)
                {
                       adjacencyList[node2].Add(new Tuple<string, int>(node1,connectionValue));
                }
         
                    
                
            } 



            public void DisplayGraph(string title)
            {
           
                 Console.WriteLine("\n"+ title +"\n");

          
            Console.WriteLine();

            // Loop through the rows (vertices)
            foreach (KeyValuePair<string,List< Tuple<string, int>>> source in adjacencyList)
            {
                // Print the row label (vertex name)
                Console.Write(source.Key +  " --> ");

                // Loop through the columns (vertices)
               foreach (Tuple<string,int> Item in source.Value)
               {
                 System.Console.Write(Item.Item1 +$"({Item.Item2})  ");
               }
                Console.WriteLine();
            }
            }

           public void RemoveEdge(string node1,string node2)
            {
                if(!adjacencyList.ContainsKey(node1))
                {
                    return;
                }
                List<Tuple<string,int>>nodeList=adjacencyList[node1];
                nodeList.RemoveAll(t=>t.Item1==node2);
                 
            }
            public bool IsEdge(string node1,string node2)
            {
                if(!adjacencyList.ContainsKey(node1))
                {
                    return false;
                }
                List<Tuple<string,int>>nodeList=adjacencyList[node1];
                return nodeList.Exists(t=>t.Item1==node2);
                 
            }
 
        }


        static void Main(string[] args)
        {Console.Clear();


         List<string> vertices = new List<string> { "A", "B", "C", "D", "E" };

        // Example 1 in Slides: Undirected Graph
          Graph graph1 = new Graph(vertices, Graph.GraphDirectionType.eUndirected);

        // Add some edges with default weights=1 between vertices
        graph1.AddEdge("A", "B", 1);
        graph1.AddEdge("A", "C", 1);
        graph1.AddEdge("B", "D", 1);
        graph1.AddEdge("C", "D", 1);
        graph1.AddEdge("B", "E", 1);
        graph1.AddEdge("D", "E", 1);

        // Display the adjacency list to visualize the graph
        graph1.DisplayGraph("Adjacency List for Example1 (Undirected Graph):");

        Console.WriteLine("\n------------------------------\n");

        // Example 2 in Slides: Directed Graph
        Graph graph2 = new Graph(vertices, Graph.GraphDirectionType.enDirected);

        // Add some edges with weights between vertices
        graph2.AddEdge("A", "A", 1);
        graph2.AddEdge("A", "B", 1);
        graph2.AddEdge("A", "C", 1);
        graph2.AddEdge("B", "E", 1);
        graph2.AddEdge("D", "B", 1);
        graph2.AddEdge("D", "C", 1);
        graph2.AddEdge("D", "E", 1);

        // Display the adjacency list to visualize the graph
        graph2.DisplayGraph("Adjacency List for Example2 (Directed Graph):");

        // Get and display the indegree and outdegree of vertex 'D'
        // Console.WriteLine("\nInDegree of vertex D: " + graph2.GetInDegree("D"));
        // Console.WriteLine("\nOutDegree of vertex D: " + graph2.GetOutDegree("D"));

        Console.WriteLine("\n------------------------------\n");

        // Example 3 in Slides: Weighted Graph
        Graph graph3 = new Graph(vertices, Graph.GraphDirectionType.eUndirected);

        // Add some edges with weights between vertices
        graph3.AddEdge("A", "B", 5);
        graph3.AddEdge("A", "C", 3);
        graph3.AddEdge("B", "D", 12);
        graph3.AddEdge("C", "D", 10);
        graph3.AddEdge("B", "E", 2);
        graph3.AddEdge("D", "E", 7);

        // Display the adjacency list to visualize the graph
        graph3.DisplayGraph("Adjacency List for Example3 (Weighted Graph):");

        // Check if there is an edge between 'A' and 'B' and display the result
        Console.WriteLine("\nIs there an edge between A and B in Graph3? " + graph3.IsEdge("A", "X"));

        // Remove the edge between 'E' and 'D'
        graph3.RemoveEdge("E", "D");

        // Display the updated adjacency list after removing the edge
        graph3.DisplayGraph("After Removing Edge between E and D:");

        Console.ReadKey ();

       

        }
    }
}