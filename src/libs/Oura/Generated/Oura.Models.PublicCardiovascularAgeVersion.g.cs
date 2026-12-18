
#nullable enable

namespace Oura
{
    /// <summary>
    /// Version of the cardiovascular age algorithm that produced a value.
    /// </summary>
    public enum PublicCardiovascularAgeVersion
    {
        /// <summary>
        ///
        /// </summary>
        V1,
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicCardiovascularAgeVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicCardiovascularAgeVersion value)
        {
            return value switch
            {
                PublicCardiovascularAgeVersion.V1 => "v1",
                PublicCardiovascularAgeVersion.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicCardiovascularAgeVersion? ToEnum(string value)
        {
            return value switch
            {
                "v1" => PublicCardiovascularAgeVersion.V1,
                "v2" => PublicCardiovascularAgeVersion.V2,
                _ => null,
            };
        }
    }
}