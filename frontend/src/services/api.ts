import { EnrichmentResponse } from "@/types";

const API_BASE_URL = "http://localhost:5242";

export async function enrichTrades(file: File): Promise<EnrichmentResponse> {
  const formData = new FormData();
  formData.append("file", file);

  const res = await fetch(`${API_BASE_URL}/api/trade/enrich`, {
    method: "POST",
    body: formData,
  });

  if (!res.ok) {
    const errorText = await res.text();
    throw new Error(errorText || `Server error: ${res.status}`);
  }

  return res.json();
}

export function getDownloadUrl(downloadPath: string): string {
  return `${API_BASE_URL}${downloadPath}`;
}
