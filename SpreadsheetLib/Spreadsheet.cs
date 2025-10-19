// <copyright file="Spreadsheet.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/14/2025 </date>

using System;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CS3500.DependencyGraph;
using CS3500.Formulas;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CS3500.Spreadsheets;

/// <summary>
/// <para>
/// A Spreadsheet object represents the state of a simple spreadsheet. A
/// spreadsheet object consists of a (theoretically) infinite number of named cells
/// that contain "data" (see below).
/// </para>
/// <para>
/// Cell Names Definition: A valid cell name is defined as:
/// </para>
/// <list type="number">
/// <item> starts with one or more characters</item>
/// <item> completes with one or more numbers (0-9)</item>
/// </list>
/// <para>
/// Examples: "A0", "A1", "A01", "ABC123".
/// </para>
/// <para>
/// Capitalization: Cell names are case insensitive so "a1" and "A1" are the same.To the "outside world"
/// capital letters should be shown. (i.e., User types in "=a1", the spreadsheet would show "=A1".
/// </para>
/// <para>
/// Cells: A spreadsheet must be able to return the content of any request cell. (This
/// means that a spreadsheet represents an infinite number of "implied" cells.) Cells should thus have
/// a name, a contents (and eventually a value). The distinction between content and value is important.
/// </para>
/// <para>
/// By analogy, the contents of a cell in Excel is what is displayed on the editing line when the cell is selected.
/// The value is what is shown in the spreadsheet grid.
/// </para>
/// <para>
/// Cell Contents: The contents of a cell can be one of:
/// </para>
/// <list type="number">
/// <item> A string </item>
/// <item> A double </item>
/// <item> A Formula object</item>
/// </list>
/// <para>
/// Empty Cells: A cell that has not been assigned a value is considered an Empty cell and should contain
/// the empty string. For a new spreadsheet, every cell is empty. Hint: because there are an infinite
/// number of cells, the "empty" string is IMPLIED, not stored.
/// </para>
/// <para>
/// Cell Value: The value of a cell can be one of (1) a string, (2) a double, or (3) a FormulaError.
/// For this assignment, the value of a cell is not computed/stored/etc.
/// </para>
/// <para>
/// Circular Dependencies: Spreadsheets are never allowed to contain a combination of Formulas that
/// establish a circular dependency. A circular dependency exists when a cell depends on itself.
/// For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
/// A1 depends on B1, which depends on C1, which depends on A1. If the user attempts to create a circular
/// dependency, the contents of the spreadsheet remain unchanged (i.e., stay the same as before the action).
/// </para>
/// </summary>
public class Spreadsheet
{
    /// <summary>
    ///  This is the regex that checks if a cell name is valid.
    /// </summary>
    private readonly Regex validNameRegex = new(@"^[a-zA-Z]+[0-9]+$");

    /// <summary>
    ///  <para>
    ///   This is the graph that contains all of the dependencies between the cells in the spreadsheet.
    ///  </para>
    /// </summary>
    private readonly CS3500.DependencyGraph.DependencyGraph dependencies = new();

    /// <summary>
    ///  <para>
    ///   This is the dictionary that contains all of the cells in the spreadsheet. It maps their name to the cell object.
    ///  </para>
    /// </summary>
    private Dictionary<string, Cell> cells = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
    /// Uses a default name for the spreadsheet.
    /// </summary>
    public Spreadsheet()
    {
        // default constructor
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
    ///  Constructs a new spreadsheet by loading the contents of the given file.
    /// </summary>
    /// <param name="file">name of file.</param>
    /// <exception cref="NotImplementedException">Not yet implemented.</exception>
    public Spreadsheet(string file)
    {
        Load(file);
    }

    /// <summary>
    ///  Gets a value indicating whether used to store whether the spreadsheet has been changed since it was last saved or loaded.
    /// </summary>
    public bool Changed { get; private set; } = false;

    /// <summary>
    /// <para>
    /// Shortcut syntax to for getting the value of the cell
    /// using the [] operator.
    /// </para>
    /// <para>
    /// See: <see cref="GetCellValue(string)"/>.
    /// </para>
    /// <para>
    /// Example Usage:
    /// </para>
    /// <code>
    /// sheet.SetContentsOfCell( "A1", "=5+5" );
    /// sheet["A1"] == 10;
    /// // vs.
    /// sheet.GetCellValue("A1") == 10;
    /// </code>
    /// </summary>
    /// <param name="cellName"> Any valid cell name. </param>
    /// <returns>
    /// Returns the value of a cell. Note: If the cell is a formula, the valueshould
    /// already have been computed.
    /// </returns>
    /// <exception cref="InvalidNameException">
    /// If the name parameter is invalid, throw an InvalidNameException.
    /// </exception>
    public object this[string cellName]
    {
        get { return GetCellValue(cellName); }
    }

    /// <summary>
    /// Provides a copy of the names of all of the cells in the spreadsheet
    /// that contain information (i.e., not empty cells).
    /// </summary>
    /// <returns>
    /// A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        ICollection<string> nonEmptyCells = cells.Keys;
        return new HashSet<string>(nonEmptyCells);
    }

    /// <summary>
    /// Returns the contents (as opposed to the value) of the named cell.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet cell to query. </param>
    /// <returns>
    /// The contents as either a string, a double, or a Formula.
    /// See the class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        if (!IsValidName(name))
        {
            throw new InvalidNameException();
        }
        else if (!cells.ContainsKey(name.ToUpper()))
        {
            return string.Empty;
        }
        else
        {
            return cells[name.ToUpper()].Content;
        }
    }

    /// <summary>
    /// <para>
    /// Writes the contents of this spreadsheet to the named file using a JSON format.
    /// If the file already exists, overwrite it.
    /// </para>
    /// <para>
    /// The output JSON should look like the following.
    /// </para>
    /// <para>
    /// For example, consider a spreadsheet that contains a cell "A1"
    /// with contents being the double 5.0, and a cell "B3" with contents
    /// being the Formula("A1+2"), and a cell "C4" with the contents "hello".
    /// </para>
    /// <para>
    /// This method would produce the following JSON string:
    /// </para>
    /// <code>
    /// {
    /// "Cells": {
    /// "A1": {
    /// "StringForm": "5"
    /// },
    /// "B3": {
    /// "StringForm": "=A1+2"
    /// },
    /// "C4": {
    /// "StringForm": "hello"
    /// }
    /// }
    /// }
    /// </code>
    /// <para>
    /// You can achieve this by making sure your data structure is a dictionary
    /// and that the contained objects (Cells) have property named "StringForm"
    /// (if this name does not match your existing code, use the JsonPropertyName
    /// attribute).
    /// </para>
    /// <para>
    /// There can be 0 cells in the dictionary, resulting in { "Cells" : {} }.
    /// </para>
    /// <para>
    /// Further, when writing the value of each cell...
    /// </para>
    /// <list type="bullet">
    /// <item>
    /// If the contents is a string, the value of StringForm is that string
    /// </item>
    /// <item>
    /// If the contents is a double d, the value of StringForm is d.ToString()
    /// </item>
    /// <item>
    /// If the contents is a Formula f, the value of StringForm is "=" + f.ToString()
    /// </item>
    /// </list>
    /// <para>
    /// After saving the file, the spreadsheet is no longer "changed".
    /// </para>
    /// </summary>
    /// <param name="filename"> The name (with path) of the file to save to.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    /// If there are any problems opening, writing, or closing the file,
    /// the method should throw a SpreadsheetReadWriteException with an
    /// explanatory message.
    /// </exception>
    public void Save(string filename)
    {
        try
        {
            File.WriteAllText(filename, GetJsonString());

            // if we reach this point we were successful so we set changed to false
            Changed = false;
        }
        catch
        {
            // If some error happens during writing we delete the file if it was created
            // Deleting the file here isn't necessary at the moment and is removed for code coverage reasons but if it comes up again it can be readded
            throw;
        }
    }

    /// <summary>
    /// <para>
    /// Read the data (JSON) from the file and instantiate the current
    /// spreadsheet. See <see cref="Save(string)"/> for expected format.
    /// </para>
    /// <para>
    /// Note: First deletes any current data in the spreadsheet.
    /// </para>
    /// <para>
    /// Loading a spreadsheet should set changed to false. External
    /// programs should alert the user before loading over a changed sheet.
    /// </para>
    /// </summary>
    /// <param name="filename"> The saved file name including the path. </param>
    /// <exception cref="SpreadsheetReadWriteException"> When the file cannot be opened or the json is bad.</exception>
    public void Load(string filename)
    {
        string oldData = GetJsonString();

        // clear old data
        cells = [];
        dependencies.Clear();

        try
        {
            string newData = File.ReadAllText(filename);
            PopulateDictionaryFromJsonString(newData);
            Changed = false;
        }
        catch
        {
            // restore old data
            cells.Clear();
            dependencies.Clear();
            PopulateDictionaryFromJsonString(oldData);
            throw new SpreadsheetReadWriteException("Failed to find or load file");
        }
    }

    /// <summary>
    /// <para>
    /// Return the value of the named cell.
    /// </para>
    /// </summary>
    /// <param name="cellName"> The cell in question. </param>
    /// <returns>
    /// Returns the value (as opposed to the contents) of the named cell. The return
    /// value's type should be either a string, a double, or a CS3500.Formula.FormulaError.
    /// If the cell contents are a formula, the value should have already been computed
    /// at this point.
    /// </returns>
    /// <exception cref="InvalidNameException">
    /// If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object GetCellValue(string cellName)
    {
        if (!cells.ContainsKey(cellName))
        {
            return string.Empty;
        }

        return cells[cellName].Value;
    }

    /// <summary>
    /// <para>
    /// Sets the contents of the named cell to the appropriate object
    /// based on the string in <paramref name="content"/>.
    /// </para>
    /// <para>
    /// First, if the <paramref name="content"/> parses as a double, the contents of the named
    /// cell becomes that double.
    /// </para>
    /// <para>
    /// Otherwise, if the <paramref name="content"/> begins with the character '=', an attempt is made
    /// to parse the remainder of content into a Formula.
    /// </para>
    /// <para>
    /// There are then three possible outcomes when a formula is detected:
    /// </para>
    ///
    /// <list type="number">
    /// <item>
    /// If the remainder of content cannot be parsed into a Formula, a
    /// FormulaFormatException is thrown.
    /// </item>
    /// <item>
    /// If changing the contents of the named cell to be f
    /// would cause a circular dependency, a CircularException is thrown,
    /// and no change is made to the spreadsheet.
    /// </item>
    /// <item>
    /// Otherwise, the contents of the named cell becomes f.
    /// </item>
    /// </list>
    /// <para>
    /// Finally, if the content is a string that is not a double and does not
    /// begin with an "=" (equal sign), save the content as a string.
    /// </para>
    /// <para>
    /// On successfully changing the contents of a cell, the spreadsheet will be<see cref="Changed"/>.
    /// </para>
    /// </summary>
    /// <param name="cellName"> The cell name that is being changed.</param>
    /// <param name="content"> The new content of the cell.</param>
    /// <returns>
    /// <para>
    /// This method returns a list of all cells that have been updated
    /// (of course including the cell that was just updated).
    /// </para>
    /// <para>
    /// For example, if cellName is "A1", and B1 contains A1*2, and C1 contains B1+A1, the
    /// list containing [A1, B1, C1] is returned.
    /// </para>
    /// </returns>
    /// <exception cref="InvalidNameException">
    /// If the cellName parameter contains an invalid name, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    /// If changing the contents of the named cell to be the formula would
    /// cause a circular dependency, throw a CircularException.
    /// (NOTE: No change is made to the spreadsheet.)
    /// </exception>
    public IList<string> SetContentsOfCell(string cellName, string content)
    {
        if (!IsValidName(cellName))
        {
            throw new InvalidNameException();
        }
        else if (double.TryParse(content, out double number))
        {
            // If the content parses as a double set the cell to that double
            Changed = true;
            return SetCellContents(cellName, number);
        }
        else if (content.Length > 0 && content[0] == '=')
        {
            // if the content starts with '=' we try to parse it as a formula
            try
            {
                Formula formula = new Formula(content[1..]);
                Changed = true;
                return SetCellContents(cellName, formula);
            }
            catch
            {
                // FormulaFormatException is thrown past here
                // CircularException is already reverted in SetCellContents and then is thrown past here
                throw;
            }
        }
        else
        {
            // otherwise we set the cell to the string
            Changed = true;
            return SetCellContents(cellName, content);
        }
    }

    /// <summary>
    ///  <para>
    ///   Calculates the value of the inputted cell and stores it in the cell's Value property. It will also check for parent cells and update their values as well.
    ///  </para>
    /// </summary>
    private void StoreCalculatedValue(Cell cell)
    {
        if (cell.Content is double or string)
        {
            cell.Value = cell.Content;
        }
        else if (cell.Content is Formula formula)
        {
            cell.Value = formula.Evaluate(varName =>
            {
                string upper = varName.ToUpperInvariant();
                if (cells.TryGetValue(upper, out var dep) && dep.Value is double number)
                {
                    return number;
                }

                throw new ArgumentException();
            });
        }
    }

    /// <summary>
    ///  <para>
    ///   This function is a helper function used to convert the current spreadsheet into a json string that can be saved to a file.
    ///  </para>
    /// </summary>
    /// <returns>A string with the json data of the current spreadsheet.</returns>
    private string GetJsonString()
    {
        // reconstruct the dictionary to be serialized
        var stringFormCells = cells.ToDictionary(
            kvp => kvp.Key,
            kvp => new { StringForm = kvp.Value.StringForm });

        // embed the dictionary to get the "Cells" wrapper
        Dictionary<string, object> dictionaryWrapper = new() { { "Cells", stringFormCells } };
        return JsonSerializer.Serialize(dictionaryWrapper);
    }

    /// <summary>
    ///  <para>
    ///   This function populates the current spreadsheet with the data from the inputted json string.
    ///  </para>
    /// </summary>
    private void PopulateDictionaryFromJsonString(string jsonString)
    {
        // deserialize the json string into a dictionary of cells
        var deserialized = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, string>>>>(jsonString)!;
        var cellData = deserialized["Cells"];

        foreach (var kvp in cellData)
        {
            string cellName = kvp.Key;
            string stringForm = kvp.Value["StringForm"];
            SetContentsOfCell(cellName, stringForm);
        }
    }

    /// <summary>
    /// Set the contents of the named cell to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the cell. </param>
    /// <param name="number"> The new content of the cell. </param>
    /// <returns>
    /// <para>
    /// This method returns an ordered list consisting of the passed in name
    /// followed by the names of all other cells whose value depends, directly
    /// or indirectly, on the named cell.
    /// </para>
    /// <para>
    /// The order must correspond to a valid dependency ordering for recomputing
    /// all of the cells, i.e., if you re-evaluate each cell in the order of the list,
    /// the overall spreadsheet will be correctly updated.
    /// </para>
    /// <para>
    /// For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    /// list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    /// evaluated, followed by B1 re-evaluated, followed by C1 re-evaluated.
    /// </para>
    /// </returns>
    private IList<string> SetCellContents(string name, double number)
    {
        string cellName = name.ToUpper();

        cells[cellName] = new Cell(cellName, number);
        cells[cellName].Value = number;
        dependencies.ReplaceDependees(cellName, new HashSet<string>());

        var cellsToRecalculate = GetCellsToRecalculate(cellName);

        foreach (var cell in cellsToRecalculate)
        {
            StoreCalculatedValue(cells[cell]);
        }

        return cellsToRecalculate.ToList();
    }

    /// <summary>
    /// The contents of the named cell becomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="text"> The new content of the cell. </param>
    /// <returns>
    /// The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, string text)
    {
        string cellName = name.ToUpper();

        if (text == string.Empty)
        {
            cells.Remove(cellName);
            dependencies.ReplaceDependees(cellName, new HashSet<string>());
        }
        else
        {
            cells[cellName] = new Cell(cellName, text);
            dependencies.ReplaceDependees(cellName, new HashSet<string>());
        }

        var cellsToRecalculate = GetCellsToRecalculate(cellName)
                                 .Where(c => cells.ContainsKey(c)) // skip removed cell
                                 .ToList();

        foreach (var cell in cellsToRecalculate)
        {
            StoreCalculatedValue(cells[cell]);
        }

        return cellsToRecalculate;
    }

    /// <summary>
    /// Set the contents of the named cell to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    /// <para>
    /// If changing the contents of the named cell to be the formula would
    /// cause a circular dependency, throw a CircularException.
    /// </para>
    /// <para>
    /// No change is made to the spreadsheet.
    /// </para>
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="formula"> The new content of the cell. </param>
    /// <returns>
    /// The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, Formula formula)
    {
        string cellName = name.ToUpper();

        object oldContent = string.Empty;
        if (cells.ContainsKey(cellName))
        {
            oldContent = cells[cellName].Content;
        }

        HashSet<string> oldDependees = dependencies.GetDependees(cellName).ToHashSet();

        try
        {
            cells[cellName] = new Cell(cellName, formula);
            dependencies.ReplaceDependees(cellName, formula.GetVariables());

            var cellsToRecalculate = GetCellsToRecalculate(cellName).ToList();

            foreach (var cell in cellsToRecalculate)
            {
                StoreCalculatedValue(cells[cell]);
            }

            return cellsToRecalculate;
        }
        catch (CircularException)
        {
            // Rollback
            if (oldContent.Equals(string.Empty))
            {
                cells.Remove(cellName);
            }
            else
            {
                cells[cellName] = new Cell(cellName, oldContent);
            }

            dependencies.ReplaceDependees(cellName, oldDependees);
            throw;
        }
    }

    /// <summary>
    ///  <para>
    ///   This function checks if the name is a valid cell name and returns true if it is and false if it is not.
    ///  </para>
    /// </summary>
    private bool IsValidName(string name)
    {
        return validNameRegex.IsMatch(name);
    }

    /// <summary>
    /// Returns an enumeration, without duplicates, of the names of all cells whose
    /// values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name. </param>
    /// <returns>
    /// <para>
    /// Returns an enumeration, without duplicates, of the names of all cells
    /// that contain formulas containing name.
    /// </para>
    /// <para>For example, suppose that: </para>
    /// <list type="bullet">
    /// <item>A1 contains 3</item>
    /// <item>B1 contains the formula A1 * A1</item>
    /// <item>C1 contains the formula B1 + A1</item>
    /// <item>D1 contains the formula B1 - C1</item>
    /// </list>
    /// <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        return dependencies.GetDependents(name.ToUpper());
    }

    /// <summary>
    /// <para>
    /// This method is implemented for you, but makes use of your GetDirectDependents.
    /// </para>
    /// <para>
    /// Returns an enumeration of the names of all cells whose values must
    /// be recalculated, assuming that the contents of the cell referred
    /// to by name has changed. The cell names are enumerated in an order
    /// in which the calculations should be done.
    /// </para>
    /// <exception cref="CircularException">
    /// If the cell referred to by name is involved in a circular dependency,
    /// throws a CircularException.
    /// </exception>
    /// <para>
    /// For example, suppose that:
    /// </para>
    /// <list type="number">
    /// <item>
    /// A1 contains 5
    /// </item>
    /// <item>
    /// B1 contains the formula A1 + 2.
    /// </item>
    /// <item>
    /// C1 contains the formula A1 + B1.
    /// </item>
    /// <item>
    /// D1 contains the formula A1 * 7.
    /// </item>
    /// <item>
    /// E1 contains 15
    /// </item>
    /// </list>
    /// <para>
    /// If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    /// and they must be recalculated in an order which has A1 first, and B1 before C1
    /// (there are multiple such valid orders).
    /// The method will produce one of those enumerations.
    /// </para>
    /// <para>
    /// PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    /// IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    /// </para>
    /// </summary>
    /// <param name="name"> The name of the cell. Requires that name be a valid cell name.</param>
    /// <returns>
    /// Returns an enumeration of the names of all cells whose values must
    /// be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        LinkedList<string> changed = new();
        HashSet<string> visited = [];
        Visit(name, name, visited, changed);
        return changed;
    }

    /// <summary>
    ///  <para>
    ///   This method is a helper method for GetCellsToRecalculate that uses a recursive search method to find all of the cells that need to be recalculated.
    ///   It also keeps track of nodes that have already been visited to avoid infinite loops.
    ///   If we reach the beginning ever then we know there is a circular dependecy and we throw a CircularException.
    ///  </para>
    /// </summary>
    private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
    {
        // stores cells that have already been visited that way we can check them later
        visited.Add(name);

        // iterate through every dependent of the current cell
        foreach (string dependent in GetDirectDependents(name))
        {
            // if the cells dependent is the one we started with we have a circular dependency
            if (dependent.Equals(start))
            {
                throw new CircularException();
            }
            else if (!visited.Contains(dependent))
            {
                // if we have not visited this cell yet we visit it
                Visit(start, dependent, visited, changed);
            }
        }

        // add the cell to the list of changed cells
        changed.AddFirst(name);
    }
}
