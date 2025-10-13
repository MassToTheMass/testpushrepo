// <copyright file="IEnumerableExtensions.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/24/2025 </date>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreadsheetTests;

/// <summary>
/// Helper methods for the tests above.
/// </summary>
public static class IEnumerableExtensions
{
    /// <summary>
    /// Check to see if the two "sets" (source and items) match, i.e.,
    /// contain exactly the same values. Note: we do not check for sequencing.
    /// </summary>
    /// <param name="source"> original container.</param>
    /// <param name="items"> elements to match against.</param>
    /// <returns> true if every element in source is in items and vice versa. They are the "same set".</returns>
    public static bool Matches(this IEnumerable<string> source, params string[]
    items)
    {
        return (source.Count() == items.Length) && items.All(item =>
        source.Contains(item));
    }
}
