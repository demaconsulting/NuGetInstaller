// Copyright (c) DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Text.RegularExpressions;
using DemaConsulting.NuGetInstaller.Cli;

namespace DemaConsulting.NuGetInstaller.Tests;

/// <summary>
///     Assertions about the root topic index that <c>nuget-installer help</c> prints.
/// </summary>
internal static class HelpIndexAssert
{
    /// <summary>
    ///     Asserts that the output carries the topic index header and that the index section lists
    ///     every root topic as an <c>id  description</c> row.
    /// </summary>
    /// <param name="output">The complete output of the help verb.</param>
    public static void ListsEveryRootTopic(string output)
    {
        // The index section is the text between the header line and the next blank line; card
        // content and see-also links elsewhere in the output also contain the topic ids
        var header = $"Help topics ({HelpCommand.ToolName} help <topic>):";
        var lines = output.Replace("\r\n", "\n").Split('\n');
        var headerIndex = Array.FindIndex(lines, line => line == header);
        Assert.True(headerIndex >= 0, $"The topic index header '{header}' was not found.");

        var section = string.Join(
            "\n",
            lines.Skip(headerIndex + 1).TakeWhile(line => line.Trim().Length > 0));

        // A row is the topic id, at least two spaces or tabs, then a non-blank description
        foreach (var topic in HelpCommand.RootCardIds)
        {
            Assert.True(
                Regex.IsMatch(section, $"(?m)^[ \\t]*{Regex.Escape(topic)}[ \\t]{{2,}}\\S"),
                $"The topic index has no 'id  description' row for '{topic}'.");
        }
    }
}
