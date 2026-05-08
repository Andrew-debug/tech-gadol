import Papa from "papaparse";
import { CSVPreview } from "@/types";

const REQUIRED_HEADERS = ["date", "productid", "currency", "price"];

export async function validateAndPreviewCSV(file: File): Promise<CSVPreview> {
  return new Promise((resolve) => {
    const reader = new FileReader();
    reader.onload = (e) => {
      try {
        const csv = e.target?.result as string;
        const result = Papa.parse(csv, {
          header: false,
          skipEmptyLines: true,
          preview: 6,
        });

        if (result.data.length === 0) {
          resolve({
            headers: [],
            rows: [],
            rowCount: 0,
            valid: false,
            error: "File is empty",
          });
          return;
        }

        const headers = (result.data[0] as string[]).map((h) => h.trim());
        const hasRequiredHeaders = REQUIRED_HEADERS.every((header) =>
          headers.map((h) => h.toLowerCase()).includes(header),
        );

        if (!hasRequiredHeaders) {
          resolve({
            headers: [],
            rows: [],
            rowCount: 0,
            valid: false,
            error: `Missing required columns. Expected: ${REQUIRED_HEADERS.join(", ")}`,
          });
          return;
        }

        const previewRows = (result.data.slice(1, 6) as string[][]).filter(
          (row) => row.some((cell) => cell),
        );

        const lines = csv.split("\n").length - 1;

        resolve({
          headers,
          rows: previewRows,
          rowCount: Math.max(lines, result.data.length),
          valid: true,
        });
      } catch (err) {
        resolve({
          headers: [],
          rows: [],
          rowCount: 0,
          valid: false,
          error: "Failed to parse CSV file",
        });
      }
    };
    reader.readAsText(file);
  });
}

export function isValidCSVFile(file: File): boolean {
  return file.type === "text/csv" || file.name.endsWith(".csv");
}
