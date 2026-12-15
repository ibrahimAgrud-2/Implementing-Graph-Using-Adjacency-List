# Adjacency List Implementation

This repository contains a simple C# implementation of a graph using an **adjacency list**. The purpose of this project is educational: to demonstrate how to represent and manipulate graphs using an adjacency list data structure.

## Overview

- **Graph representation**: A dictionary mapping each vertex to a list of edges (neighbor + weight).
- **Supported graph types**: Directed and Undirected graphs.
- **Operations**: Add edge, remove edge, display graph, check edge existence, compute indegree/outdegree.

## Classes & Methods

- `Graph` class:
  - `enGraphDirectionType` enum (`Directed`, `unDirected`).
  - Constructor initializes adjacency list from a list of vertices.
  - `AddEdge(source, destination, weight)`: Adds a weighted edge; for undirected graphs adds the reverse edge as well.
  - `RemoveEdge(source, destination)`: Removes edge; for undirected also removes reverse.
  - `DisplayGraph(message)`: Prints the adjacency list.
  - `IsEdge(source, destination)`: Returns `true` if an edge exists.
  - `GetInDegree(vertex)`: Returns number of edges pointing to the vertex.
  - `GetOutDegree(vertex)`: Returns number of edges outgoing from the vertex.

## Usage

See `Program.Main` for example usage creating undirected, directed, and weighted graphs, adding edges, displaying the list, checking edges, and computing degrees.

## Learning Objective

The main goal was to understand the **adjacency list** concept: how vertices and edges are stored, how adding/removing edges works, and how to compute graph metrics like indegree/outdegree. This simple implementation serves as a foundation for more complex graph algorithms.
