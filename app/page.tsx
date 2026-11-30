import { SkyBeaconApp } from "@/components/SkyBeaconApp";
import { CameraJourneyPrototype } from "@/components/prototypes/camera-journey/CameraJourneyPrototype";

interface HomeProps {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}

export default async function Home({ searchParams }: HomeProps) {
  const params = await searchParams;
  const requestedVariant = Array.isArray(params.variant) ? params.variant[0] : params.variant;

  if (
    process.env.NODE_ENV !== "production" &&
    (requestedVariant === "A" || requestedVariant === "B" || requestedVariant === "C")
  ) {
    return <CameraJourneyPrototype initialVariant={requestedVariant} />;
  }

  return <SkyBeaconApp />;
}
