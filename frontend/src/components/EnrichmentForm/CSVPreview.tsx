import { CSVPreview as CSVPreviewType } from "@/types";

interface CSVPreviewProps {
  preview: CSVPreviewType;
  isLoading: boolean;
  onUpload: () => void;
}

export function CSVPreview({ preview, isLoading, onUpload }: CSVPreviewProps) {
  if (!preview.valid) {
    return (
      <div className="p-4 bg-red-50 border border-red-200 rounded-lg">
        <p className="text-red-800">
          <strong>Invalid CSV:</strong> {preview.error}
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h2 className="font-semibold text-slate-900">Preview</h2>
        <span className="text-sm text-slate-600">
          {preview.rowCount.toLocaleString()} rows detected
        </span>
      </div>

      <div className="overflow-x-auto border border-slate-200 rounded-lg">
        <table className="w-full text-sm">
          <thead className="bg-slate-100 border-b border-slate-200">
            <tr>
              {preview.headers.map((header, i) => (
                <th
                  key={i}
                  className="px-4 py-2 text-left text-slate-700 font-medium"
                >
                  {header}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {preview.rows.map((row, i) => (
              <tr
                key={i}
                className="border-b border-slate-200 hover:bg-slate-50"
              >
                {row.map((cell, j) => (
                  <td key={j} className="px-4 py-2 text-slate-600">
                    {cell}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <button
        onClick={onUpload}
        disabled={isLoading}
        className="w-full bg-green-600 text-white py-3 rounded-lg hover:bg-green-700 disabled:bg-gray-400 transition-colors font-medium text-lg"
      >
        {isLoading ? "Processing..." : "Enrich and Download"}
      </button>
    </div>
  );
}
