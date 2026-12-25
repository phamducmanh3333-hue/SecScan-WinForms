using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ScannerCore.Models;

namespace ScannerCore.Interfaces
{
    /// <summary>
    /// Interface đa hình (Open/Closed Principle): Mọi bộ quét mới chỉ cần cài đặt IScanner
    /// và đăng ký vào ScanEngine mà không phải sửa mã nguồn giao diện.
    /// </summary>
    public interface IScanner
    {
        string Category { get; }

        Task<List<Finding>> ScanAsync(
            Target target,
            IReadOnlyDictionary<string, ScanRule> activeRules,
            IProgress<(int percent, string message)>? progress,
            CancellationToken ct);
    }
}