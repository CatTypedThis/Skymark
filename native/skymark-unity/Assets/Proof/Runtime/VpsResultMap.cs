using Google.XR.ARCoreExtensions;

namespace Skymark.Proof
{
    // Normalizes the pinned Extensions VpsAvailability outcomes into retained evidence.
    // A VPS result is coverage evidence about a place; it is not a localization
    // success and does not substitute for the Earth state that delivered it.
    public static class VpsResultMap
    {
        public static VpsAvailabilityResult Result(VpsAvailability result, double observedAt) =>
            new VpsAvailabilityResult { Outcome = OutcomeName(result), RawResult = result.ToString(), ObservedAt = observedAt };

        public static string OutcomeName(VpsAvailability result)
        {
            switch (result)
            {
                case VpsAvailability.Available: return "vps-available";
                case VpsAvailability.Unavailable: return "vps-unavailable";
                case VpsAvailability.ErrorInternal: return "vps-service-failed";
                case VpsAvailability.ErrorNetworkConnection: return "vps-network-unavailable";
                case VpsAvailability.ErrorNotAuthorized: return "vps-authorization-failed";
                case VpsAvailability.ErrorResourceExhausted: return "vps-quota-exhausted";
                default: return "vps-unknown";
            }
        }

        public static Capability CapabilityOf(VpsAvailability result)
        {
            switch (result)
            {
                case VpsAvailability.Available: return Capability.Supported;
                case VpsAvailability.Unavailable: return Capability.Unsupported;
                case VpsAvailability.Unknown: return Capability.Unknown;
                case VpsAvailability.ErrorInternal:
                case VpsAvailability.ErrorNetworkConnection:
                case VpsAvailability.ErrorNotAuthorized:
                case VpsAvailability.ErrorResourceExhausted:
                    return Capability.Failed;
                default: return Capability.Unknown;
            }
        }
    }
}
