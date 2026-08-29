import { CalendarRange } from "lucide-react";

export function BrandMark({ size = 48 }: Readonly<{ size?: number }>) {
  return (
    <div
      className="flex items-center justify-center rounded-2xl bg-blue-600 text-white shadow-sm"
      style={{ width: size, height: size }}
      aria-label="Resource Scheduler"
    >
      <CalendarRange size={Math.round(size * 0.52)} strokeWidth={2.2} aria-hidden="true" />
    </div>
  );
}

export default function AppLoader() {
  return (
    <div className="fixed inset-0 bg-gray-100/70 flex items-center justify-center z-9999">
      <div className="animate-pulse rounded-3xl bg-white p-4 shadow-lg">
        <BrandMark size={72} />
      </div>
    </div>
  );
}
