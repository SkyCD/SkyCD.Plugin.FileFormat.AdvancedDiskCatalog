using System;

namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

/// <summary>
/// Raised when an Advanced Disk Catalog violates the documented container structure.
/// </summary>
public abstract class AdcCorruptException(string detail)
    : InvalidOperationException($"Advanced Disk Catalog is corrupt: {detail}");
