interface LoaderProps {
  message?: string;
}

export function Loader({ message = "Processing file..." }: LoaderProps) {
  return (
    <div className="flex flex-col items-center justify-center p-8">
      <div className="relative w-12 h-12 mb-4">
        <div className="absolute inset-0 rounded-full border-4 border-slate-200"></div>
        <div className="absolute inset-0 rounded-full border-4 border-transparent border-t-blue-600 border-r-blue-600 animate-spin"></div>
      </div>
      <p className="text-slate-600 font-medium text-center">{message}</p>
    </div>
  );
}
