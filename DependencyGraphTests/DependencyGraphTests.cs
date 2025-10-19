// <copyright file="DependencyGraphTests.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/14/2025 </date>

/// <summary>
///  <para>
///   This project was created to continue the process of building a Spreadsheet application for CS 3500 at the University of Utah.
///  </para>
///  <remarks>
///   This was made by Mason Christopherson.
///   Stress test was provided on canvas with no claimed ownership.
///  </remarks>
/// </summary>

using CS3500.DependencyGraph;

namespace DependencyGraphTests;

/// <summary>
///  <para>
///   Class that stores all of the DependencyGraph tests.
///  </para>
/// <remarks>
///  The class doens't contain a specific test for the AddDependency function because there is no way to check that it worked without using other functions in the DependencyGraph class.
/// </remarks>
/// </summary>
[TestClass]
public sealed class DependencyGraphTests
{
    /// <summary>
    ///  <para>
    ///   This test checks that the dependency graph first accepts the addition of a dependency. Then it checks that one is a dependent of the other but makes sure the reverse is false.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void HasDependents_CheckForDependents_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        Assert.IsTrue(dg.HasDependents("A1"));
        Assert.IsFalse(dg.HasDependents("B2"));
    }

    /// <summary>
    ///  <para>
    ///   This test checks that the dependency graph first accepts the addition of a dependency. Then it checks that one is a dependee of the other but makes sure the reverse is false.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void HasDependees_CheckForNewDependees_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        Assert.IsTrue(dg.HasDependees("B2"));
        Assert.IsFalse(dg.HasDependees("A1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the size of the dependency graph is 0 when it is first created.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Size_CheckSizeOfNewGraph_Zero()
    {
        DependencyGraph dg = new();
        Assert.IsTrue(dg.Size == 0);
    }

    /// <summary>
    ///  <para>
    ///   This test tests the size function of the dependency graph by adding three dependencies and making sure the size is 3.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Size_CheckSizeAfterAddingThreeDependencies_Three()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");
        Assert.IsTrue(dg.Size == 3);
    }

    /// <summary>
    ///  <para>
    ///   This test will test the GetDependents function by adding three dependencies and making sure that the correct dependents are returned.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetDependents_CheckDependentsOfNode_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");

        HashSet<string> dependentsOfA1 = new() { "B2", "C3" }; // Creates a new HashSet with the expected dependents of A1
        CollectionAssert.AreEquivalent(dependentsOfA1.ToList(), dg.GetDependents("A1").ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test will test the GetDependees function by adding three dependencies and making sure that the correct dependees are returned.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetDependees_CheckDependeesOfNode_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");

        HashSet<string> dependeesOfC3 = new() { "A1", "B2" }; // Creates a new HashSet with the expected dependees of C3
        CollectionAssert.AreEquivalent(dependeesOfC3.ToList(), dg.GetDependees("C3").ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test will test the RemoveDependency function by adding a dependency and making sure that the size of the graph is decreased after the removal.
    ///   Then it will check that the dependent and dependee no longer have each other in their lists.
    ///  </para>
    ///  <remarks>
    ///   If this test is wrong make sure to check the Size, HasDependents, HasDependees, AddDependency functions before changing this one because this will use those methods in order to check RemoveDependency.
    /// </summary>
    [TestMethod]
    public void RemoveDependency_CheckSizeAndListsAfterRemoval_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.RemoveDependency("A1", "B2");
        Assert.IsTrue(dg.Size == 0); // Check that the size is 0 after removing the dependency
        Assert.IsFalse(dg.HasDependents("A1")); // Check that A1 no longer has dependents
        Assert.IsFalse(dg.HasDependees("B2")); // Check that B2 no longer has dependees
    }

    /// <summary>
    ///  <para>
    ///   This test will test the ReplaceDependents function by adding three dependencies and then replacing the dependents of one of the nodes.
    ///  </para>
    ///  <remarks>
    ///   If this test is wrong make sure to check the AddDependency and GetDependents functions before changing this one because this will use those methods in order to check ReplaceDependents.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_CheckDependentsAfterReplacement_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");
        HashSet<string> newDependents = new() { "D4", "E5" }; // Creates a new HashSet with the new dependents of A1
        dg.ReplaceDependents("A1", newDependents);
        CollectionAssert.AreEquivalent(newDependents.ToList(), dg.GetDependents("A1").ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test will test the ReplaceDependees function by adding three dependencies and then replacing the dependees of one of the nodes.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_CheckDependeesAfterReplacement_Valid()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");
        HashSet<string> newDependees = new() { "D4", "E5" }; // Creates a new HashSet with the new dependees of C3
        dg.ReplaceDependees("C3", newDependees);
        CollectionAssert.AreEquivalent(newDependees.ToList(), dg.GetDependees("C3").ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test will test replacing a dependent that does not have dependees yet.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_CheckDependeesAfterReplacement_NoPreviousDependees()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");
        HashSet<string> newDependees = new() { "D4", "E5" }; // Creates a new HashSet with the new dependees of D4
        dg.ReplaceDependents("D4", newDependees);
        CollectionAssert.AreEquivalent(newDependees.ToList(), dg.GetDependents("D4").ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test will first create a bunch of strings to use as nodes in the dependency graph.
    ///   Then it will add and remove many dependencies a couple times over.
    ///   This process will timeout after 2 seconds.
    ///   The process allows us to make sure that the dependency graph can handle a large amount of data and operations in a short amount of time.
    ///  </para>
    /// </summary>
    [TestMethod]
    [Timeout(2000)]
    public void StressTest()
    {
        DependencyGraph dg = new();

        // A bunch of strings to use
        const int SIZE = 200;
        string[] letters = new string[SIZE];
        for (int i = 0; i < SIZE; i++)
        {
            letters[i] = string.Empty + ((char)('a' + i));
        }

        // The correct answers
        HashSet<string>[] dependents = new HashSet<string>[SIZE];
        HashSet<string>[] dependees = new HashSet<string>[SIZE];
        for (int i = 0; i < SIZE; i++)
        {
            dependents[i] = [];
            dependees[i] = [];
        }

        // Add a bunch of dependencies
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 1; j < SIZE; j++)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }

        // Remove a bunch of dependencies
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 4; j < SIZE; j += 4)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }

        // Add some back
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 1; j < SIZE; j += 2)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }

        // Remove some more
        for (int i = 0; i < SIZE; i += 2)
        {
            for (int j = i + 3; j < SIZE; j += 3)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }

        // Make sure everything is right
        for (int i = 0; i < SIZE; i++)
        {
            Assert.IsTrue(dependents[i].SetEquals(new
            HashSet<string>(dg.GetDependents(letters[i]))));
            Assert.IsTrue(dependees[i].SetEquals(new
            HashSet<string>(dg.GetDependees(letters[i]))));
        }
    }

    /// <summary>
    ///  <para>
    ///   This makes sure that clearing the dependency grpah works as expected.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Clear_CheckSizeAfterClear_Zero()
    {
        DependencyGraph dg = new();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "C3");
        dg.AddDependency("B2", "C3");
        dg.Clear();
        Assert.IsTrue(dg.Size == 0);
    }
}
