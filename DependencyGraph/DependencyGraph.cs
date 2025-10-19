// <copyright file="DependencyGraph.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/14/2025 </date>

using System.Xml.Linq;

namespace CS3500.DependencyGraph;

/// <summary>
/// <para>
/// (s1,t1) is an ordered pair of strings, meaning t1 depends on s1.
/// (in other words: s1 must be evaluated before t1.)
/// </para>
/// <para>
/// A DependencyGraph can be modeled as a set of ordered pairs of strings.
/// Two ordered pairs (s1,t1) and (s2,t2) are considered equal if and only
/// if s1 equals s2 and t1 equals t2.
/// </para>
/// <remarks>
/// Recall that sets never contain duplicates.
/// If an attempt is made to add an element to a set, and the element is already
/// in the set, the set remains unchanged.
/// </remarks>
/// <para>
/// Given a DependencyGraph DG:
/// </para>
/// <list type="number">
/// <item>
/// If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
/// (The set of things that depend on s.)
/// </item>
/// <item>
/// If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
/// (The set of things that s depends on.)
/// </item>
/// </list>
/// <para>
/// For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}.
/// </para>
/// <code>
/// dependents("a") = {"b", "c"}
/// dependents("b") = {"d"}
/// dependents("c") = {}
/// dependents("d") = {"d"}
/// dependees("a") = {}
/// dependees("b") = {"a"}
/// dependees("c") = {"a"}
/// dependees("d") = {"b", "d"}
/// </code>
/// </summary>
public class DependencyGraph
{
    /// <summary>
    ///  <para>
    ///   create a dictionary to hold the dependents where the key is the node and the value is a hashset of dependents.
    ///  </para>
    /// </summary>
    private Dictionary<string, HashSet<string>> dependents = new();

    /// <summary>
    ///  <para>
    ///   Create a dictionary to hold the dependees where the key is the node and the value is a hashset of dependees.
    ///  </para>
    /// </summary>
    private Dictionary<string, HashSet<string>> dependees = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyGraph"/> class.
    /// The initial DependencyGraph is empty.
    /// </summary>
    public DependencyGraph()
    {
    }

    /// <summary>
    /// Gets the number of ordered pairs in the DependencyGraph.
    /// </summary>
    public int Size
    {
        get
        {
            int size = 0;
            foreach (KeyValuePair<string, HashSet<string>> entry in dependents)
            {
                size += entry.Value.Count;
            }

            return size;
        }
    }

    /// <summary>
    /// Reports whether the given node has dependents (i.e., other nodes depend on it).
    /// </summary>
    /// <param name="nodeName"> The name of the node.</param>
    /// <returns> true if the node has dependents. </returns>
    public bool HasDependents(string nodeName)
    {
        return dependents.ContainsKey(nodeName) && dependents[nodeName].Count > 0;
    }

    /// <summary>
    /// Reports whether the given node has dependees (i.e., depends on one or more other nodes).
    /// </summary>
    /// <returns> true if the node has dependees.</returns>
    /// <param name="nodeName">The name of the node.</param>
    public bool HasDependees(string nodeName)
    {
        return dependees.ContainsKey(nodeName) && dependees[nodeName].Count > 0;
    }

    /// <summary>
    /// <para>
    /// Returns the dependents of the node with the given name.
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependents of nodeName. </returns>
    public IEnumerable<string> GetDependents(string nodeName)
    {
        if (dependents.ContainsKey(nodeName))
        {
            return new HashSet<string>(dependents[nodeName]);
        }
        else
        {
            return new HashSet<string>();
        }
    }

    /// <summary>
    /// <para>
    /// Returns the dependees of the node with the given name.
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependees of nodeName. </returns>
    public IEnumerable<string> GetDependees(string nodeName)
    {
        if (dependees.ContainsKey(nodeName))
        {
            return new HashSet<string>(dependees[nodeName]);
        }
        else
        {
            return new HashSet<string>();
        }
    }

    /// <summary>
    /// <para>
    /// Adds the ordered pair (dependee, dependent), if it doesn't already exist (otherwise nothing happens).
    /// </para>
    /// <para>
    /// This can be thought of as: dependee must be evaluated before dependent.
    /// </para>
    /// </summary>
    /// <param name="dependee"> The name of the node that must be evaluated first.</param>
    /// <param name="dependent"> The name of the node that cannot be evaluated until after the other node has been. </param>
    public void AddDependency(string dependee, string dependent)
    {
        if (!dependents.ContainsKey(dependee))
        {
            dependents[dependee] = new HashSet<string>();
        }

        dependents[dependee].Add(dependent);
        if (!dependees.ContainsKey(dependent))
        {
            dependees[dependent] = new HashSet<string>();
        }

        dependees[dependent].Add(dependee);
    }

    /// <summary>
    /// <para>
    /// Removes the ordered pair (dependee, dependent), if it exists (otherwise nothing happens).
    /// </para>
    /// </summary>
    /// <param name="dependee"> The name of the node that must be evaluated first.</param>
    /// <param name="dependent"> The name of the node that cannot be evaluated until the other node has been. </param>
    public void RemoveDependency(string dependee, string dependent)
    {
        if (dependents.ContainsKey(dependee))
        {
            dependents[dependee].Remove(dependent);
            if (dependents[dependee].Count == 0)
            {
                dependents.Remove(dependee);
            }
        }

        if (dependees.ContainsKey(dependent))
        {
            dependees[dependent].Remove(dependee);
            if (dependees[dependent].Count == 0)
            {
                dependees.Remove(dependent);
            }
        }
    }

    /// <summary>
    /// Removes all existing ordered pairs of the form (nodeName, *). Then, for each
    /// t in newDependents, adds the ordered pair (nodeName, t).
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependents are being replaced. </param>
    /// <param name="newDependents"> The new dependents for nodeName. </param>
    public void ReplaceDependents(string nodeName, IEnumerable<string> newDependents)
    {
        foreach (string oldDependent in GetDependents(nodeName).ToList())
        {
            RemoveDependency(nodeName, oldDependent);
        }

        foreach (string dependent in newDependents)
        {
            AddDependency(nodeName, dependent);
        }
    }

    /// <summary>
    /// <para>
    /// Removes all existing ordered pairs of the form (*, nodeName). Then, for each
    /// t in newDependees, adds the ordered pair (t, nodeName).
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependees are being replaced. </param>
    /// <param name="newDependees"> The new dependees for nodeName. Could be empty.</param>
    public void ReplaceDependees(string nodeName, IEnumerable<string> newDependees)
    {
        foreach (string oldDependee in GetDependees(nodeName).ToList())
        {
            RemoveDependency(oldDependee, nodeName);
        }

        foreach (string dependee in newDependees)
        {
            AddDependency(dependee, nodeName);
        }
    }

    /// <summary>
    ///  clears all the dependencies in the dependency graph.
    /// </summary>
    public void Clear()
    {
        foreach (string key in dependents.Keys.ToList())
        {
            dependents[key].Clear();
        }
    }
}
