export interface EnrichmentResponse {
  message: string;
  totalTrades: number;
  downloadUrl: string;
  fileName: string;
}

export interface CSVPreview {
  headers: string[];
  rows: string[][];
  rowCount: number;
  valid: boolean;
  error?: string;
}
