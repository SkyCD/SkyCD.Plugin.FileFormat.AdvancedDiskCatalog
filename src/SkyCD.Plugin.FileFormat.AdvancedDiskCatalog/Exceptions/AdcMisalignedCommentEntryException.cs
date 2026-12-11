namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcMisalignedCommentEntryException()
    : AdcCorruptException("comment entry has an odd byte length or offset.");
