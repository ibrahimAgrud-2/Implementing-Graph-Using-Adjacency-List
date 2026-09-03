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


            int[,] adjacencyMatrix;

            Dictionary<string,List<Tuple<string,int>>>test=new  Dictionary<string,List<Tuple<string,int>>>();

            List<string> Vertices;

            Dictionary<string,int>nodesIndex;
            public Graph(List<string> vertices,GraphDirectionType enGraphDirectionType)
            {
                //eleman sayısı kadar dizi oluştur. Mesela 3 elemanlı ise 3x3 array
                adjacencyMatrix=new int[vertices.Count,vertices.Count];
                this.Vertices=vertices;
                this.enGraphDirectionType=enGraphDirectionType;

                nodesIndex=new Dictionary<string, int>();

                for (int i = 0; i < vertices.Count; i++)
                {
                    nodesIndex[vertices[i]]=i;
                    //şöyle bir şey oluyor. nodesIndex[A]=2 gibi. Yani key value birleştirmesi yapıyor.
                }
            }

            public void AddEdge(string node1,string node2,int connectionValue)
            {

                
                if(nodesIndex.ContainsKey(node1)&&nodesIndex.ContainsKey(node2))
                {
                     adjacencyMatrix[nodesIndex[node1],nodesIndex[node2]]=connectionValue;
                   
                     if(enGraphDirectionType==GraphDirectionType.eUndirected)
                    {
                          adjacencyMatrix[nodesIndex[node2],nodesIndex[node1]]=connectionValue;
                    }
                }
            } 



            public void DisplayMatix(string title)
            {
           
                 Console.WriteLine("\n"+ title +"\n");

            // Print the header row (vertex labels)
            Console.Write("  ");
            foreach (var vertex in nodesIndex.Keys)
            {
                Console.Write(vertex + " ");
            }
            Console.WriteLine();

            // Loop through the rows (vertices)
            foreach (var source in nodesIndex)
            {
                // Print the row label (vertex name)
                Console.Write(source.Key + " ");

                // Loop through the columns (vertices)
                for (int j = 0; j < Vertices.Count; j++)
                {
                    // Print the value at _adjacencyMatrix[source.Value, j]
                    Console.Write(adjacencyMatrix[source.Value, j] + " ");
                }
                Console.WriteLine();
            }
            }


            //Bir Node'un Outdegree'si almak için matriste o node'un bulunduğu satıra bakarak bulabilrisn. 
            //Sıfır dışındaki tüm değerler +1 olarak hesaplanır. Yani 0 kenar yok demek
            public int GetOutdegree(string node)
            {
                byte counter=0;
                 int rowIndex=nodesIndex[node];
                if(nodesIndex.ContainsKey(node))
                {
                for (int i = 0; i <Vertices.Count; i++)
                {
                    if(adjacencyMatrix[rowIndex,i]!=0)
                        {
                            counter++;
                        }
                }
                }
                return counter;
                
            }

            //Bir Node'un İndegree'si almak için matriste o node'un bulunduğu kolona bakarak bulabilrisn. 
            //Sıfır dışındaki tüm değerler +1 olarak hesaplanır. Yani 0 kenar yok demek

             public int GetIntdegree(string node)
            {
                int counter=0;
                int ColumnIndex=nodesIndex[node];
                if(Vertices.Contains(node))
                {
                for (int i = 0; i <Vertices.Count; i++)
                {
                    if(adjacencyMatrix[i,ColumnIndex]!=0)
                        {
                            counter++;
                        }
                }
                }
                return counter;
                
            }


            public bool NodesHaveConnection(string node1,string node2)
            {

                    //Eğer node dictionarty'de yoksa exception fırlatmasın
                            if(!nodesIndex.TryGetValue(node1, out int columnIndex) || 
                !nodesIndex.TryGetValue(node2, out int rowIndex))
                {
                    return false;
                }
                return adjacencyMatrix[columnIndex, rowIndex] > 0;
            }


            public void RemoveEdge(string node1,string node2)
            {
                   //Eğer node dictionarty'de yoksa exception fırlatmasın
                if(!nodesIndex.TryGetValue(node1, out int columnIndex) || 
                !nodesIndex.TryGetValue(node2, out int rowIndex))
                {
                    return;
                }
                //eğer matrix undirected olursa hem row hem de kolonu sıfırlaman gekekri. 
                //Mesela Add("A","B",1) olduğunda bunu hem AB hem de BA ikilisi ekleniyor. 
                //Bu yüzden bu şekikde silme yapılmalı. 
                 adjacencyMatrix[columnIndex,rowIndex]=0;
                 adjacencyMatrix[rowIndex,columnIndex]=0;
            }
        }


        static void Main(string[] args)
        {


            List<string>vertices=new List<string>(){"A","B","C","D","E"};
            
              
            //example1
            Graph graph1=new Graph(vertices,Graph.GraphDirectionType.eUndirected);
            
            graph1.AddEdge("A","B",1);
            graph1.AddEdge("A","C",1);
            graph1.AddEdge("B","D",1);
            graph1.AddEdge("C","D",1);
            graph1.AddEdge("B","E",1);
            graph1.AddEdge("D","E",1);

            graph1.DisplayMatix("Matrix Example 1 (Undirected Graph)");
         

        }
    }
}