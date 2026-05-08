import { EnrichmentResponse } from "@/types";

interface SuccessStateProps {
  response: EnrichmentResponse;
  onDownload: () => void;
  onReset: () => void;
}

export function SuccessState({
  response,
  onDownload,
  onReset,
}: SuccessStateProps) {
  return (
    <div className="bg-white rounded-lg shadow-lg p-8">
      <div className="text-center mb-6">
        <div className="inline-flex items-center justify-center w-16 h-16 bg-green-100 rounded-full mb-4">
          <svg
            className="w-8 h-8 text-green-600"
            fill="currentColor"
            viewBox="0 0 20 20"
          >
            <path
              fillRule="evenodd"
              d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z"
              clipRule="evenodd"
            />
          </svg>
        </div>
        <h2 className="text-2xl font-bold text-slate-900 mb-2">Success!</h2>
        <p className="text-slate-600 mb-4">
          Your data has been enriched with product information.
        </p>
      </div>

      <div className="bg-slate-50 rounded-lg p-6 mb-6 border border-slate-200">
        <div className="text-center">
          <p className="text-slate-600 mb-2">Enriched Trades</p>
          <p className="text-4xl font-bold text-green-600">
            {response.totalTrades.toLocaleString()}
          </p>
        </div>
      </div>

      <button
        onClick={onDownload}
        className="w-full bg-blue-600 text-white py-3 rounded-lg hover:bg-blue-700 transition-colors font-medium text-lg mb-4 flex items-center justify-center gap-2"
      >
        <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 20 20">
          <path d="M4 12a1 1 0 001 1h10a1 1 0 110-2H5a1 1 0 00-1 1zm0-4a1 1 0 001 1h10a1 1 0 110-2H5a1 1 0 00-1 1z" />
        </svg>
        Download {response.fileName}
      </button>

      <button
        onClick={onReset}
        className="w-full bg-slate-200 text-slate-700 py-3 rounded-lg hover:bg-slate-300 transition-colors font-medium"
      >
        Upload Another File
      </button>
    </div>
  );
}
