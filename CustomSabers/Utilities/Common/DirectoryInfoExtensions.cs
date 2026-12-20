using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CustomSabersLite.Utilities.Common;

internal static class DirectoryInfoExtensions
{
    /// <summary>
    /// Filters a sequence of DirectoryInfos, removing duplicates based on the full path
    /// </summary>
    /// <param name="directoryInfos">The sequence of directories to filter</param>
    /// <returns>A sequence of distinct DirectoryInfos</returns>
    public static IEnumerable<DirectoryInfo> DistinctByPath(this IEnumerable<DirectoryInfo> directoryInfos) =>
        directoryInfos.GroupBy(directoryInfo => directoryInfo.FullName).Select(group => group.First());
}
